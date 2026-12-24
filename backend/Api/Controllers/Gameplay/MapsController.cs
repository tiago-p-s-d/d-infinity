using Api.Data;
using Api.Models.Gameplay;
using Api.Models.Gameplay.Groups;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Api.Controllers.Gameplay;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MapsController(AppDbContext context) : BaseGameplayController
{
    private readonly AppDbContext _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MapModel>>> GetMyMaps([FromQuery] int? campaignId = null, [FromQuery] int? systemId = null)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var query = _context.Maps
            .Include(m => m.MapGroup)
            .Where(m => m.CreatedBy == userId);

        if (campaignId.HasValue)
        {
            var campaign = await _context.Campaigns
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == campaignId.Value);

            if (campaign != null)
            {
                var sysGroupIds = await _context.SystemMapGroups
                    .AsNoTracking()
                    .Where(sm => sm.SystemId == campaign.SystemId)
                    .Select(sm => sm.MapGroupId)
                    .ToListAsync();

                query = query.Where(m =>
                    m.CampaignId == campaignId.Value ||
                    m.SystemId == campaign.SystemId ||
                    (m.MapGroupId.HasValue && sysGroupIds.Contains(m.MapGroupId.Value)));
            }
        }
        else if (systemId.HasValue)
        {
            var sysGroupIds = await _context.SystemMapGroups
                .AsNoTracking()
                .Where(sm => sm.SystemId == systemId.Value)
                .Select(sm => sm.MapGroupId)
                .ToListAsync();

            query = query.Where(m =>
                m.SystemId == systemId.Value ||
                (m.MapGroupId.HasValue && sysGroupIds.Contains(m.MapGroupId.Value)));
        }

        return await query
            .OrderByDescending(m => m.Id)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<MapModel>> CreateMap(MapModel map)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        map.CreatedBy = userId.Value;
        map.Creator = null;
        map.MapGroup = null;

        _context.Maps.Add(map);
        await _context.SaveChangesAsync();

        var newMap = await _context.Maps
            .Include(m => m.MapGroup)
            .FirstOrDefaultAsync(m => m.Id == map.Id);

        return Ok(newMap);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMap(int id, MapModel map)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var existingMap = await _context.Maps.FindAsync(id);

        if (existingMap == null) return NotFound();
        if (existingMap.CreatedBy != userId) return Forbid();

        existingMap.Name = map.Name;
        existingMap.MapImage = map.MapImage;
        existingMap.MapGroupId = map.MapGroupId;
        existingMap.CampaignId = map.CampaignId;
        existingMap.SystemId = map.SystemId;

        await _context.SaveChangesAsync();
        return Ok(existingMap);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMap(int id)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var map = await _context.Maps.FindAsync(id);

        if (map == null) return NotFound();
        if (map.CreatedBy != userId) return Forbid();

        _context.Maps.Remove(map);
        await _context.SaveChangesAsync();

        return NoContent();
    }


    [HttpGet("groups")]
    public async Task<ActionResult<IEnumerable<MapGroup>>> GetGroups()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        return await _context.MapGroups
            .Where(g => g.CreatedBy == userId && !g.IsGlobal)
            .ToListAsync();
    }

    [HttpPost("groups")]
    public async Task<ActionResult<MapGroup>> CreateGroup([FromBody] MapGroup group)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        if (string.IsNullOrEmpty(group.Name)) return BadRequest("Name is required");

        group.CreatedBy = userId;
        group.Creator = null;

        _context.MapGroups.Add(group);
        await _context.SaveChangesAsync();

        return Ok(group);
    }

}