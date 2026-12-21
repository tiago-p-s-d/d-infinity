using Api.Data;
using Api.DTOs.Gameplay;
using Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers.Gameplay;

[Route("api/[controller]")]
public class CampaignSessionController(AppDbContext context, CampaignAccessService access) : BaseGameplayController
{
    private readonly AppDbContext _context = context;
    private readonly CampaignAccessService _access = access;

    /// <summary>Encerra a sessão salvando a posição final dos tokens. Somente o DM.</summary>
    [HttpPost("campaigns/{campaignId:int}/end-session")]
    public async Task<IActionResult> EndSession(int campaignId, [FromBody] EndSessionRequestDto request)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();
        if (!await _access.IsDmAsync(campaignId, userId.Value)) return Forbid();

        var tokenIds = request.Tokens.Select(t => t.TokenId).ToList();
        var tokensFromDb = await _context.MapTokens
            .Where(t => t.MapId == request.MapId && tokenIds.Contains(t.Id))
            .ToListAsync();

        var positions = request.Tokens
            .Where(t => double.IsFinite(t.CoordX) && double.IsFinite(t.CoordY))
            .GroupBy(t => t.TokenId)
            .ToDictionary(g => g.Key, g => g.Last());

        foreach (var token in tokensFromDb)
        {
            if (positions.TryGetValue(token.Id, out var newPos))
            {
                token.CoordX = newPos.CoordX;
                token.CoordY = newPos.CoordY;
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Session ended and token positions saved successfully." });
    }
}
