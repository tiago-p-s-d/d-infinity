using System.ComponentModel.DataAnnotations;
using Api.Data;
using Api.Hubs;
using Api.Models.Gameplay;
using Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers.Gameplay;

public class CreateTokenRequestDto
{
    [Range(1, int.MaxValue)]
    public int CampaignId { get; set; }

    [Required, MaxLength(100)]
    public required string Name { get; set; }

    /// <summary>Imagem em Base64 (aceita prefixo data URL).</summary>
    [Required]
    public required string TokenImage { get; set; }

    public int? CharacterSheetId { get; set; }
    public int? OwnerUserId { get; set; }
    public double CoordX { get; set; } = 50;
    public double CoordY { get; set; } = 50;

    [Range(0.25, 20)]
    public double Size { get; set; } = 1.0;
}

[Route("api/[controller]")]
public class MapTokensController(
    AppDbContext context,
    CampaignAccessService access,
    IHubContext<ChatHub> hub) : BaseGameplayController
{
    private const int MaxImageBytes = 2 * 1024 * 1024;

    private readonly AppDbContext _context = context;
    private readonly CampaignAccessService _access = access;
    private readonly IHubContext<ChatHub> _hub = hub;

    /// <summary>Tokens do mapa ativo da campanha. Qualquer membro pode consultar.</summary>
    [HttpGet("map/{mapId:int}")]
    public async Task<IActionResult> GetTokensByMap(int mapId, [FromQuery] int campaignId)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();
        if (!await _access.IsMemberAsync(campaignId, userId.Value)) return Forbid();

        var activeMapId = await _context.Campaigns.AsNoTracking()
            .Where(c => c.Id == campaignId)
            .Select(c => c.CurrentMapId)
            .FirstOrDefaultAsync();
        if (activeMapId != mapId) return Forbid();

        var dmIds = _context.CampaignMembers
            .Where(m => m.CampaignId == campaignId && m.IsDm)
            .Select(m => m.UserId);

        var tokens = await _context.MapTokens.AsNoTracking()
            .Where(t => t.MapId == mapId)
            .Select(t => new
            {
                t.Id,
                t.Name,
                // byte[] -> data URL, consumida direto pelo [src] do <img>
                TokenImage = "data:image/png;base64," + Convert.ToBase64String(t.TokenImage),
                t.CoordX,
                t.CoordY,
                t.Size,
                t.MapId,
                t.CharacterSheetId,
                t.OwnerUserId,
                // Tokens de jogadores são as fontes de visão do fog of war; os do DM (monstros/NPCs) não.
                OwnerIsDm = t.OwnerUserId != null && dmIds.Contains(t.OwnerUserId.Value)
            })
            .ToListAsync();

        return Ok(tokens);
    }

    [HttpPost]
    public async Task<IActionResult> CreateToken([FromBody] CreateTokenRequestDto dto)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var isDm = await _access.GetRoleAsync(dto.CampaignId, userId.Value);
        if (isDm == null) return Forbid();

        var mapId = await _context.Campaigns.AsNoTracking()
            .Where(c => c.Id == dto.CampaignId)
            .Select(c => c.CurrentMapId)
            .FirstOrDefaultAsync();
        if (mapId == null) return BadRequest(new { message = "The campaign has no active map." });

        // Jogador só cria o próprio token; o DM pode criar em nome de outro membro.
        var ownerId = isDm == true ? dto.OwnerUserId ?? userId.Value : userId.Value;
        if (ownerId != userId && !await _access.IsMemberAsync(dto.CampaignId, ownerId))
            return BadRequest(new { message = "Owner is not a member of this campaign." });

        if (isDm == false &&
            await _context.MapTokens.AnyAsync(t => t.MapId == mapId && t.OwnerUserId == ownerId))
            return Conflict(new { message = "You already have a token on this map." });

        int? sheetId = null;
        if (dto.CharacterSheetId is > 0)
        {
            sheetId = await _context.CharacterSheets.AsNoTracking()
                .Where(s => s.Id == dto.CharacterSheetId && s.CampaignId == dto.CampaignId)
                .Select(s => (int?)s.Id)
                .FirstOrDefaultAsync();
            if (sheetId == null) return BadRequest(new { message = "Character sheet does not belong to this campaign." });
        }
        else if (isDm == false)
        {
            sheetId = await _context.CharacterSheets.AsNoTracking()
                .Where(s => s.PlayerId == ownerId && s.CampaignId == dto.CampaignId)
                .Select(s => (int?)s.Id)
                .FirstOrDefaultAsync();
            if (sheetId == null)
                return BadRequest(new { message = "Character Sheet not found for this user. A sheet is required to bind the token." });
        }
        // Tokens do DM (monstros, NPCs) não precisam de ficha.

        var base64 = dto.TokenImage;
        var comma = base64.IndexOf(',');
        if (comma >= 0) base64 = base64[(comma + 1)..];

        byte[] imageBytes;
        try { imageBytes = Convert.FromBase64String(base64); }
        catch (FormatException) { return BadRequest(new { message = "Token image is not valid Base64." }); }
        if (imageBytes.Length is 0 or > MaxImageBytes)
            return BadRequest(new { message = $"Token image must be between 1 byte and {MaxImageBytes / 1024 / 1024} MB." });

        var token = new MapTokenModel
        {
            Name = dto.Name.Trim(),
            TokenImage = imageBytes,
            MapId = mapId.Value,
            CharacterSheetId = sheetId,
            OwnerUserId = ownerId,
            CoordX = dto.CoordX,
            CoordY = dto.CoordY,
            Size = dto.Size
        };

        _context.MapTokens.Add(token);
        await _context.SaveChangesAsync();

        var created = new
        {
            token.Id,
            token.Name,
            TokenImage = "data:image/png;base64," + Convert.ToBase64String(token.TokenImage),
            token.CoordX,
            token.CoordY,
            token.Size,
            token.MapId,
            token.CharacterSheetId,
            token.OwnerUserId,
            OwnerIsDm = isDm == true && ownerId == userId
        };

        // Os demais participantes passam a ver o novo token sem precisar recarregar a página.
        await _hub.Clients.Group(ChatHub.RoomName(dto.CampaignId)).SendAsync("ReceiveTokenCreated", created);

        return CreatedAtAction(nameof(GetTokensByMap), new { mapId = token.MapId, campaignId = dto.CampaignId }, created);
    }

    [HttpDelete("{tokenId:int}")]
    public async Task<IActionResult> DeleteToken(int tokenId, [FromQuery] int campaignId)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var isDm = await _access.GetRoleAsync(campaignId, userId.Value);
        if (isDm != true) return Forbid();

        var activeMapId = await _context.Campaigns.AsNoTracking()
            .Where(c => c.Id == campaignId)
            .Select(c => c.CurrentMapId)
            .FirstOrDefaultAsync();

        var token = await _context.MapTokens
            .FirstOrDefaultAsync(t => t.Id == tokenId && (activeMapId == null || t.MapId == activeMapId));

        if (token == null) return NotFound();

        _context.MapTokens.Remove(token);
        await _context.SaveChangesAsync();

        await _hub.Clients.Group(ChatHub.RoomName(campaignId)).SendAsync("ReceiveTokenDeleted", tokenId);

        return NoContent();
    }
}
