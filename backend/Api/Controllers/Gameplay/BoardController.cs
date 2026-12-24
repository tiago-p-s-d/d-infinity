using Api.Data;
using Api.DTOs.Gameplay;
using Api.Hubs;
using Api.Models.Gameplay;
using Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers.Gameplay;

/// <summary>
/// Estado do tabuleiro gerenciado exclusivamente pelo DM: calibragem do grid, fog of war e
/// objetos que bloqueiam visão. Toda escrita é persistida e depois difundida para a sala via SignalR.
/// </summary>
[Route("api/campaigns/{campaignId:int}/board")]
public class BoardController(
    AppDbContext context,
    CampaignAccessService access,
    IHubContext<ChatHub> hub) : BaseGameplayController
{
    private const int MaxObstaclesPerMap = 2000;
    private const double MaxCoordinate = 1_000_000;

    private readonly AppDbContext _context = context;
    private readonly CampaignAccessService _access = access;
    private readonly IHubContext<ChatHub> _hub = hub;

    // ---------- Fog of war ----------

    [HttpGet("fog")]
    public async Task<IActionResult> GetFog(int campaignId)
    {
        if (await RequireRoleAsync(campaignId, dmOnly: false) is { } denied) return denied;

        var campaign = await _context.Campaigns.AsNoTracking().FirstOrDefaultAsync(c => c.Id == campaignId);
        if (campaign == null) return NotFound();

        return Ok(await BuildFogStateAsync(campaign.FogEnabled, campaign.FogVisionRadius, campaign.CurrentMapId));
    }

    [HttpPut("fog")]
    public async Task<IActionResult> UpdateFog(int campaignId, [FromBody] FogSettingsRequest request)
    {
        if (await RequireRoleAsync(campaignId, dmOnly: true) is { } denied) return denied;

        var campaign = await _context.Campaigns.FirstOrDefaultAsync(c => c.Id == campaignId);
        if (campaign == null) return NotFound();

        campaign.FogEnabled = request.Enabled;
        campaign.FogVisionRadius = request.VisionRadius;
        await _context.SaveChangesAsync();

        await BroadcastAsync(campaignId, "ReceiveFogSettings",
            new { enabled = campaign.FogEnabled, visionRadius = campaign.FogVisionRadius });

        return Ok(await BuildFogStateAsync(campaign.FogEnabled, campaign.FogVisionRadius, campaign.CurrentMapId));
    }

    // ---------- Objetos que bloqueiam visão ----------

    [HttpPost("obstacles")]
    public async Task<IActionResult> CreateObstacle(int campaignId, [FromBody] CreateObstacleRequest request)
    {
        if (await RequireRoleAsync(campaignId, dmOnly: true) is { } denied) return denied;

        var kind = request.Kind.Trim().ToLowerInvariant();
        if (!MapObstacle.AllowedKinds.Contains(kind))
            return BadRequest(new { message = $"Kind must be one of: {string.Join(", ", MapObstacle.AllowedKinds)}." });

        if (!new[] { request.X1, request.Y1, request.X2, request.Y2 }.All(v => double.IsFinite(v) && Math.Abs(v) <= MaxCoordinate))
            return BadRequest(new { message = "Invalid coordinates." });

        if (request.X1 == request.X2 && request.Y1 == request.Y2)
            return BadRequest(new { message = "Obstacle must have a non-zero length." });

        var mapId = await GetActiveMapIdAsync(campaignId);
        if (mapId == null) return BadRequest(new { message = "The campaign has no active map." });

        if (await _context.MapObstacles.CountAsync(o => o.MapId == mapId) >= MaxObstaclesPerMap)
            return BadRequest(new { message = $"Limit of {MaxObstaclesPerMap} objects per map reached." });

        _context.MapObstacles.Add(new MapObstacle
        {
            MapId = mapId.Value,
            Kind = kind,
            X1 = request.X1, Y1 = request.Y1, X2 = request.X2, Y2 = request.Y2,
            BlocksVision = request.BlocksVision,
            CreatedBy = GetUserId()!.Value
        });
        await _context.SaveChangesAsync();

        return await BroadcastObstaclesAsync(campaignId, mapId.Value);
    }

    [HttpPut("obstacles/{obstacleId:int}")]
    public async Task<IActionResult> UpdateObstacle(int campaignId, int obstacleId, [FromBody] UpdateObstacleRequest request)
    {
        if (await RequireRoleAsync(campaignId, dmOnly: true) is { } denied) return denied;

        var mapId = await GetActiveMapIdAsync(campaignId);
        var obstacle = await _context.MapObstacles.FirstOrDefaultAsync(o => o.Id == obstacleId && o.MapId == mapId);
        if (obstacle == null) return NotFound();

        if (request.Kind != null)
        {
            var kind = request.Kind.Trim().ToLowerInvariant();
            if (!MapObstacle.AllowedKinds.Contains(kind)) return BadRequest(new { message = "Invalid kind." });
            obstacle.Kind = kind;
        }
        if (request.BlocksVision.HasValue) obstacle.BlocksVision = request.BlocksVision.Value;

        await _context.SaveChangesAsync();
        return await BroadcastObstaclesAsync(campaignId, obstacle.MapId);
    }

    [HttpDelete("obstacles/{obstacleId:int}")]
    public async Task<IActionResult> DeleteObstacle(int campaignId, int obstacleId)
    {
        if (await RequireRoleAsync(campaignId, dmOnly: true) is { } denied) return denied;

        var mapId = await GetActiveMapIdAsync(campaignId);
        var obstacle = await _context.MapObstacles.FirstOrDefaultAsync(o => o.Id == obstacleId && o.MapId == mapId);
        if (obstacle == null) return NotFound();

        _context.MapObstacles.Remove(obstacle);
        await _context.SaveChangesAsync();
        return await BroadcastObstaclesAsync(campaignId, obstacle.MapId);
    }

    // ---------- Calibragem do grid ----------

    [HttpPut("grid")]
    public async Task<IActionResult> UpdateGrid(int campaignId, [FromBody] GridSettingsRequest request)
    {
        if (await RequireRoleAsync(campaignId, dmOnly: true) is { } denied) return denied;

        var mapId = await GetActiveMapIdAsync(campaignId);
        var map = mapId == null ? null : await _context.Maps.FirstOrDefaultAsync(m => m.Id == mapId);
        if (map == null) return BadRequest(new { message = "The campaign has no active map." });

        map.GridCellSize = request.CellSize;
        map.GridOffsetX = request.OffsetX;
        map.GridOffsetY = request.OffsetY;
        map.ScalePerCell = request.ScalePerCell;
        map.ScaleUnit = request.ScaleUnit.Trim();
        await _context.SaveChangesAsync();

        var payload = new { mapId = map.Id, cellSize = map.GridCellSize, offsetX = map.GridOffsetX, offsetY = map.GridOffsetY, scalePerCell = map.ScalePerCell, scaleUnit = map.ScaleUnit };
        await BroadcastAsync(campaignId, "ReceiveGridSettings", payload);
        return Ok(payload);
    }

    // ---------- Helpers ----------

    /// <summary>Retorna a resposta de erro (401/403) ou null se o usuário tem o papel exigido.</summary>
    private async Task<IActionResult?> RequireRoleAsync(int campaignId, bool dmOnly)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var isDm = await _access.GetRoleAsync(campaignId, userId.Value);
        if (isDm == null) return Forbid();
        if (dmOnly && isDm != true) return Forbid();
        return null;
    }

    private Task<int?> GetActiveMapIdAsync(int campaignId) =>
        _context.Campaigns.AsNoTracking()
            .Where(c => c.Id == campaignId)
            .Select(c => c.CurrentMapId)
            .FirstOrDefaultAsync();

    private async Task<FogStateDto> BuildFogStateAsync(bool enabled, double radius, int? mapId)
    {
        if (mapId == null) return new(enabled, radius, null, [], null);

        var grid = await _context.Maps.AsNoTracking()
            .Where(m => m.Id == mapId)
            .Select(m => new GridStateDto(m.GridCellSize, m.GridOffsetX, m.GridOffsetY, m.ScalePerCell, m.ScaleUnit))
            .FirstOrDefaultAsync();

        return new(enabled, radius, mapId, await LoadObstaclesAsync(mapId.Value), grid);
    }

    private async Task<List<MapObstacleDto>> LoadObstaclesAsync(int mapId) =>
        await _context.MapObstacles.AsNoTracking()
            .Where(o => o.MapId == mapId)
            .OrderBy(o => o.Id)
            .Select(o => new MapObstacleDto(o.Id, o.Kind, o.X1, o.Y1, o.X2, o.Y2, o.BlocksVision))
            .ToListAsync();

    private async Task<IActionResult> BroadcastObstaclesAsync(int campaignId, int mapId)
    {
        var obstacles = await LoadObstaclesAsync(mapId);
        await BroadcastAsync(campaignId, "ReceiveObstacles", new { mapId, obstacles });
        return Ok(obstacles);
    }

    private Task BroadcastAsync(int campaignId, string method, object payload) =>
        _hub.Clients.Group(ChatHub.RoomName(campaignId)).SendAsync(method, payload);
}
