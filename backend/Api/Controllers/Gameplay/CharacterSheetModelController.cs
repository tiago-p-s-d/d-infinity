using Api.Data;
using Api.Models.Gameplay;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Text.Json;

namespace Api.Controllers.Gameplay;

[ApiController]
[Route("api/character-sheet-model")]
[Authorize]
public class CharacterSheetModelController(AppDbContext context) : BaseGameplayController
{
    private readonly AppDbContext _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CharacterSheetModel>>> GetMyModels()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        return await _context.CharacterSheetModels
            .Where(m => m.CreatedBy == userId || m.IsGlobal)
            .OrderByDescending(m => m.IsGlobal)
            .ThenByDescending(m => m.Id)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CharacterSheetModel>> GetById(int id)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var model = await _context.CharacterSheetModels
            .FirstOrDefaultAsync(m => m.Id == id && (m.CreatedBy == userId || m.IsGlobal));

        if (model == null) return NotFound();
        return model;
    }

    [HttpGet("by-system/{systemId}")]
    public async Task<IActionResult> GetBySystem(int systemId)
    {
        var system = await _context.Systems
            .FirstOrDefaultAsync(s => s.Id == systemId);

        if (system == null) return NotFound("System not found.");

        var model = await _context.CharacterSheetModels
            .FirstOrDefaultAsync(m => m.Id == system.CharacterSheetId);

        if (model == null) return NotFound("No character sheet model linked to this system.");

        return Ok(new
        {
            model.Id,
            model.Name,
            model.Template,
            Definitions = JsonSerializer.Deserialize<object>(model.Definitions)
        });
    }

    [HttpPost]
    public async Task<ActionResult<CharacterSheetModel>> Create(CharacterSheetModel model)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        model.CreatedBy = userId.Value;
        model.Creator = null;

        _context.CharacterSheetModels.Add(model);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CharacterSheetModel model)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        if (id != model.Id) return BadRequest();

        var existing = await _context.CharacterSheetModels.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (existing == null) return NotFound("Model not found.");
        if (existing.IsGlobal || existing.CreatedBy != userId) return Forbid();

        model.CreatedBy = userId.Value;
        model.IsGlobal = false;
        model.Creator = null;
        _context.Entry(model).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return Ok(model);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var model = await _context.CharacterSheetModels
            .FirstOrDefaultAsync(m => m.Id == id);

        if (model == null) return NotFound();
        if (model.IsGlobal || model.CreatedBy != userId) return Forbid();

        _context.CharacterSheetModels.Remove(model);
        await _context.SaveChangesAsync();
        return NoContent();
    }

}