using Api.DTOs.Gameplay;
using Api.Data;
using Api.Extensions;
using Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Api.Hubs;

/// <summary>
/// Hub em tempo real da sala de sessão. Toda chamada revalida no servidor o vínculo do usuário
/// com a campanha: o cliente nunca é considerado confiável.
///  - Membros: entrar/sair da sala e mover o próprio token.
///  - DM: mudar o estado do mapa, mover qualquer token e encerrar a sessão.
/// </summary>
[Authorize]
public class ChatHub(CampaignAccessService access, AppDbContext context) : Hub
{
    private readonly CampaignAccessService _access = access;
    private readonly AppDbContext _context = context;

    public static string RoomName(int campaignId) => $"campaign_{campaignId}";

    public async Task JoinCampaignRoom(int campaignId)
    {
        await RequireMemberAsync(campaignId);
        await Groups.AddToGroupAsync(Context.ConnectionId, RoomName(campaignId));
    }

    public Task LeaveCampaignRoom(int campaignId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, RoomName(campaignId));

    public async Task UpdateMapState(int campaignId, int mapId, string mapUrl, double zoom, int gridCellSize)
    {
        await RequireDmAsync(campaignId);

        var mapState = new { campaignId, mapId, mapUrl, zoom, gridCellSize };
        await Clients.Group(RoomName(campaignId)).SendAsync("ReceiveMapState", mapState);
    }

    public async Task MoveToken(int campaignId, MoveTokenDto dto)
    {
        var (userId, isDm) = await RequireMemberAsync(campaignId);

        if (!double.IsFinite(dto.CoordX) || !double.IsFinite(dto.CoordY) || dto.CoordX < 0 || dto.CoordY < 0)
            throw new HubException("Invalid coordinates.");

        var token = await _context.MapTokens
            .FirstOrDefaultAsync(t => t.Id == dto.TokenId) ?? throw new HubException("Token not found.");

        var currentMapId = await _context.Campaigns.AsNoTracking()
            .Where(c => c.Id == campaignId)
            .Select(c => c.CurrentMapId)
            .FirstOrDefaultAsync();

        // O token precisa estar no mapa ativo desta campanha, senão daria para mexer em tokens de outras mesas.
        if (currentMapId == null || token.MapId != currentMapId)
            throw new HubException("Token does not belong to this campaign's active map.");

        if (!isDm && token.OwnerUserId != userId)
            throw new HubException("You can only move your own token.");

        // Persiste a nova posição: ao recarregar a página os tokens continuam onde foram deixados.
        token.CoordX = dto.CoordX;
        token.CoordY = dto.CoordY;
        await _context.SaveChangesAsync();

        var movementPayload = new
        {
            tokenId = dto.TokenId,
            coordX = dto.CoordX,
            coordY = dto.CoordY,
            movedByUserId = userId
        };

        await Clients.Group(RoomName(campaignId)).SendAsync("ReceiveTokenMoved", movementPayload);
    }

    private static readonly string[] MeasureModes = ["ruler", "circle", "square", "cone"];

    /// <summary>Mostra a régua de quem está medindo para os demais da sala. Qualquer membro pode usar.</summary>
    public async Task ShareMeasure(int campaignId, MeasureDto dto)
    {
        var (userId, _) = await RequireMemberAsync(campaignId);

        if (!MeasureModes.Contains(dto.Mode) ||
            !new[] { dto.X1, dto.Y1, dto.X2, dto.Y2 }.All(v => double.IsFinite(v) && Math.Abs(v) <= 1_000_000))
            throw new HubException("Invalid measurement.");

        await Clients.OthersInGroup(RoomName(campaignId)).SendAsync("ReceiveMeasure", new
        {
            userId,
            userName = Context.User.GetUserName("Player"),
            mode = dto.Mode,
            x1 = dto.X1, y1 = dto.Y1, x2 = dto.X2, y2 = dto.Y2
        });
    }

    public async Task ClearMeasure(int campaignId)
    {
        var (userId, _) = await RequireMemberAsync(campaignId);
        await Clients.OthersInGroup(RoomName(campaignId)).SendAsync("ReceiveMeasureCleared", new { userId });
    }

    public async Task NotifySessionEnded(int campaignId)
    {
        await RequireDmAsync(campaignId);
        await Clients.Group(RoomName(campaignId)).SendAsync("ReceiveSessionEnded");
    }

    private async Task<(int UserId, bool IsDm)> RequireMemberAsync(int campaignId)
    {
        var userId = Context.User.GetUserId() ?? throw new HubException("Unauthorized.");
        var isDm = await _access.GetRoleAsync(campaignId, userId)
                   ?? throw new HubException("You are not a member of this campaign.");
        return (userId, isDm);
    }

    private async Task RequireDmAsync(int campaignId)
    {
        var (_, isDm) = await RequireMemberAsync(campaignId);
        if (!isDm) throw new HubException("Only the DM can do this.");
    }
}
