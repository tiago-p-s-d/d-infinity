using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

/// <summary>
/// Fonte única das regras "quem pode fazer o quê numa campanha".
/// Usada por controllers e pelo hub do SignalR.
/// </summary>
public class CampaignAccessService(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public Task<bool> IsMemberAsync(int campaignId, int userId) =>
        _context.CampaignMembers.AsNoTracking()
            .AnyAsync(m => m.CampaignId == campaignId && m.UserId == userId);

    public Task<bool> IsDmAsync(int campaignId, int userId) =>
        _context.CampaignMembers.AsNoTracking()
            .AnyAsync(m => m.CampaignId == campaignId && m.UserId == userId && m.IsDm);

    /// <summary>Retorna null se o usuário não é membro; senão, se é DM.</summary>
    public async Task<bool?> GetRoleAsync(int campaignId, int userId)
    {
        var member = await _context.CampaignMembers.AsNoTracking()
            .Where(m => m.CampaignId == campaignId && m.UserId == userId)
            .Select(m => new { m.IsDm })
            .FirstOrDefaultAsync();

        return member?.IsDm;
    }
}
