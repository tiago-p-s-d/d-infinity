using Api.Data;
using Api.Models.Gameplay;
using Api.Models.Gameplay.Groups;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers.Gameplay;

public class SystemCreateDto
{
    public string Name { get; set; } = string.Empty;
    public int CharacterSheetId { get; set; }
    public int CurrencyId { get; set; }
    public int? ClassesId { get; set; }
    public List<int> ItemsId { get; set; } = [];
    public List<int> SpellsId { get; set; } = [];
    public List<int> SkillsId { get; set; } = [];
    public List<int> RacesId { get; set; } = [];
    public List<int> MapsId { get; set; } = [];
}

public class SystemCloneDto
{
    public string? Name { get; set; }
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SystemController(AppDbContext context) : BaseGameplayController
{
    private readonly AppDbContext _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SystemModel>>> GetMySystems()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();
        return await _context.Systems
            .Include(s => s.SystemRaces)
            .Include(s => s.SystemItems)
            .Include(s => s.SystemSpells)
            .Include(s => s.SystemSkills)
            .Include(s => s.SystemMaps)
            .Where(s => s.CreatedBy == userId || s.IsGlobal)
            .OrderByDescending(s => s.IsGlobal)
            .ThenByDescending(s => s.Id)
            .ToListAsync();
    }

    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetSystemDetails(int id)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var system = await _context.Systems
            .AsNoTracking()
            .Include(s => s.SystemRaces)
            .Include(s => s.SystemItems)
            .Include(s => s.SystemSpells)
            .Include(s => s.SystemSkills)
            .Include(s => s.SystemMaps)
            .FirstOrDefaultAsync(s => s.Id == id && (s.CreatedBy == userId || s.IsGlobal));

        if (system == null) return NotFound("System not found or access denied.");

        var sheetModel = await _context.CharacterSheetModels
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == system.CharacterSheetId);

        var currency = await _context.Currencies
            .AsNoTracking()
            .Include(c => c.Values)
            .FirstOrDefaultAsync(c => c.Id == system.CurrencyId);

        var classes = system.ClassesId.HasValue
            ? await _context.Classes
                .AsNoTracking()
                .Where(c => c.ClassGroupId == system.ClassesId.Value)
                .OrderBy(c => c.Id)
                .ToListAsync()
            : [];

        var raceGroupIds = system.SystemRaces.Select(r => r.RaceGroupId).ToList();
        var races = await _context.Races
            .AsNoTracking()
            .Where(r => raceGroupIds.Contains(r.RaceGroupId))
            .OrderBy(r => r.Id)
            .ToListAsync();

        var itemGroupIds = system.SystemItems.Select(i => i.ItemGroupId).ToList();
        var items = await _context.Items
            .AsNoTracking()
            .Where(i => itemGroupIds.Contains(i.ItemGroupId))
            .OrderBy(i => i.Id)
            .ToListAsync();

        var spellGroupIds = system.SystemSpells.Select(sp => sp.SpellGroupId).ToList();
        var spells = await _context.Spells
            .AsNoTracking()
            .Where(sp => spellGroupIds.Contains(sp.SpellGroupId))
            .OrderBy(sp => sp.Id)
            .ToListAsync();

        var skillGroupIds = system.SystemSkills.Select(sk => sk.SkillGroupId).ToList();
        var skills = await _context.Skills
            .AsNoTracking()
            .Where(sk => skillGroupIds.Contains(sk.SkillGroupId))
            .OrderBy(sk => sk.Id)
            .ToListAsync();

        return Ok(new
        {
            system = new
            {
                system.Id,
                system.Name,
                system.IsGlobal,
                system.CharacterSheetId,
                system.CurrencyId,
                system.ClassesId
            },
            characterSheetModel = sheetModel,
            currency,
            classes,
            races,
            items,
            spells,
            skills
        });
    }

    [HttpPost]
    public async Task<ActionResult<SystemModel>> CreateSystem(SystemCreateDto dto)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var system = new SystemModel
        {
            Name = dto.Name,
            CharacterSheetId = dto.CharacterSheetId,
            CurrencyId = dto.CurrencyId,
            ClassesId = dto.ClassesId,
            CreatedBy = userId.Value,
            IsGlobal = false,

            // Convertemos os arrays de IDs do Angular para as entidades de ligação
            SystemRaces = dto.RacesId.Select(id => new SystemRaceGroup { RaceGroupId = id }).ToList(),
            SystemItems = dto.ItemsId.Select(id => new SystemItemGroup { ItemGroupId = id }).ToList(),
            SystemSpells = dto.SpellsId.Select(id => new SystemSpellGroup { SpellGroupId = id }).ToList(),
            SystemSkills = dto.SkillsId.Select(id => new SystemSkillGroup { SkillGroupId = id }).ToList(),
            SystemMaps = dto.MapsId.Select(id => new SystemMapGroup { MapGroupId = id }).ToList()
        };

        _context.Systems.Add(system);
        await _context.SaveChangesAsync();

        return Ok(system);
    }

    [HttpPost("{id}/clone")]
    public async Task<ActionResult<SystemModel>> CloneSystem(int id, [FromBody] SystemCloneDto? dto = null)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var source = await _context.Systems
            .Include(s => s.SystemRaces)
            .Include(s => s.SystemItems)
            .Include(s => s.SystemSpells)
            .Include(s => s.SystemSkills)
            .Include(s => s.SystemMaps)
            .FirstOrDefaultAsync(s => s.Id == id && (s.IsGlobal || s.CreatedBy == userId));

        if (source == null) return NotFound("System not found or access denied.");

        var cloneName = !string.IsNullOrWhiteSpace(dto?.Name)
            ? dto.Name.Trim()
            : $"{source.Name} (Copy)";

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Clone Character Sheet Model
            var sourceSheet = await _context.CharacterSheetModels
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == source.CharacterSheetId);
            if (sourceSheet == null) return BadRequest("Source character sheet model not found.");

            var clonedSheet = new CharacterSheetModel
            {
                Name = $"{sourceSheet.Name} ({cloneName})",
                Definitions = sourceSheet.Definitions,
                Template = sourceSheet.Template,
                CreatedBy = userId.Value,
                IsGlobal = false
            };
            _context.CharacterSheetModels.Add(clonedSheet);
            await _context.SaveChangesAsync();

            // 2. Clone Currency & Values
            var sourceCurrency = await _context.Currencies
                .AsNoTracking()
                .Include(c => c.Values)
                .FirstOrDefaultAsync(c => c.Id == source.CurrencyId);
            if (sourceCurrency == null) return BadRequest("Source currency not found.");

            var clonedCurrency = new Currency
            {
                Name = $"{sourceCurrency.Name} ({cloneName})",
                CreatedBy = userId.Value,
                IsGlobal = false,
                Values = sourceCurrency.Values.Select(v => new CurrencyValue
                {
                    Name = v.Name,
                    ConversionRate = v.ConversionRate
                }).ToList()
            };
            _context.Currencies.Add(clonedCurrency);
            await _context.SaveChangesAsync();

            // 3. Clone Class Group & Classes (if present)
            int? clonedClassGroupId = null;
            if (source.ClassesId.HasValue)
            {
                var sourceClassGroup = await _context.ClassGroups
                    .AsNoTracking()
                    .Include(g => g.Classes)
                    .FirstOrDefaultAsync(g => g.Id == source.ClassesId.Value);

                if (sourceClassGroup != null)
                {
                    var clonedClassGroup = new ClassGroup
                    {
                        Name = $"{sourceClassGroup.Name} ({cloneName})",
                        Description = sourceClassGroup.Description,
                        CreatedBy = userId.Value,
                        IsGlobal = false,
                        Classes = sourceClassGroup.Classes.Select(c => new ClassModel
                        {
                            Name = c.Name,
                            About = c.About,
                            Definitions = c.Definitions,
                            CreatedBy = userId.Value,
                            IsGlobal = false
                        }).ToList()
                    };
                    _context.ClassGroups.Add(clonedClassGroup);
                    await _context.SaveChangesAsync();
                    clonedClassGroupId = clonedClassGroup.Id;
                }
            }

            // 4. Clone Race Groups & Races
            var clonedRaceLinks = new List<SystemRaceGroup>();
            foreach (var link in source.SystemRaces)
            {
                var srcGroup = await _context.RaceGroups
                    .AsNoTracking()
                    .Include(g => g.Races)
                    .FirstOrDefaultAsync(g => g.Id == link.RaceGroupId);
                if (srcGroup == null) continue;

                var clonedGroup = new RaceGroup
                {
                    Name = $"{srcGroup.Name} ({cloneName})",
                    Description = srcGroup.Description,
                    CreatedBy = userId.Value,
                    IsGlobal = false,
                    Races = srcGroup.Races.Select(r => new Race
                    {
                        Name = r.Name,
                        About = r.About,
                        Modifiers = r.Modifiers,
                        CreatedBy = userId.Value,
                        IsGlobal = false
                    }).ToList()
                };
                _context.RaceGroups.Add(clonedGroup);
                await _context.SaveChangesAsync();
                clonedRaceLinks.Add(new SystemRaceGroup { RaceGroupId = clonedGroup.Id });
            }

            // 5. Clone Item Groups & Items
            var clonedItemLinks = new List<SystemItemGroup>();
            foreach (var link in source.SystemItems)
            {
                var srcGroup = await _context.ItemGroups
                    .AsNoTracking()
                    .Include(g => g.Items)
                    .FirstOrDefaultAsync(g => g.Id == link.ItemGroupId);
                if (srcGroup == null) continue;

                var clonedGroup = new ItemGroup
                {
                    Name = $"{srcGroup.Name} ({cloneName})",
                    Description = srcGroup.Description,
                    CreatedBy = userId.Value,
                    IsGlobal = false,
                    Items = srcGroup.Items.Select(i => new Item
                    {
                        Name = i.Name,
                        Description = i.Description,
                        Definitions = i.Definitions,
                        CreatedBy = userId.Value,
                        IsGlobal = false
                    }).ToList()
                };
                _context.ItemGroups.Add(clonedGroup);
                await _context.SaveChangesAsync();
                clonedItemLinks.Add(new SystemItemGroup { ItemGroupId = clonedGroup.Id });
            }

            // 6. Clone Spell Groups & Spells
            var clonedSpellLinks = new List<SystemSpellGroup>();
            foreach (var link in source.SystemSpells)
            {
                var srcGroup = await _context.SpellGroups
                    .AsNoTracking()
                    .Include(g => g.Spells)
                    .FirstOrDefaultAsync(g => g.Id == link.SpellGroupId);
                if (srcGroup == null) continue;

                var clonedGroup = new SpellGroup
                {
                    Name = $"{srcGroup.Name} ({cloneName})",
                    Description = srcGroup.Description,
                    CreatedBy = userId.Value,
                    IsGlobal = false,
                    Spells = srcGroup.Spells.Select(sp => new Spell
                    {
                        Name = sp.Name,
                        About = sp.About,
                        Effect = sp.Effect,
                        CreatedBy = userId.Value,
                        IsGlobal = false
                    }).ToList()
                };
                _context.SpellGroups.Add(clonedGroup);
                await _context.SaveChangesAsync();
                clonedSpellLinks.Add(new SystemSpellGroup { SpellGroupId = clonedGroup.Id });
            }

            // 7. Clone Skill Groups & Skills
            var clonedSkillLinks = new List<SystemSkillGroup>();
            foreach (var link in source.SystemSkills)
            {
                var srcGroup = await _context.SkillGroups
                    .AsNoTracking()
                    .Include(g => g.Skills)
                    .FirstOrDefaultAsync(g => g.Id == link.SkillGroupId);
                if (srcGroup == null) continue;

                var clonedGroup = new SkillGroup
                {
                    Name = $"{srcGroup.Name} ({cloneName})",
                    Description = srcGroup.Description,
                    CreatedBy = userId.Value,
                    IsGlobal = false,
                    Skills = srcGroup.Skills.Select(sk => new Skill
                    {
                        Name = sk.Name,
                        About = sk.About,
                        Effect = sk.Effect,
                        CreatedBy = userId.Value,
                        IsGlobal = false
                    }).ToList()
                };
                _context.SkillGroups.Add(clonedGroup);
                await _context.SaveChangesAsync();
                clonedSkillLinks.Add(new SystemSkillGroup { SkillGroupId = clonedGroup.Id });
            }

            // 8. Create Cloned System
            var clonedSystem = new SystemModel
            {
                Name = cloneName,
                CreatedBy = userId.Value,
                IsGlobal = false,
                CharacterSheetId = clonedSheet.Id,
                CurrencyId = clonedCurrency.Id,
                ClassesId = clonedClassGroupId,
                SkillTreeId = source.SkillTreeId,
                SystemRaces = clonedRaceLinks,
                SystemItems = clonedItemLinks,
                SystemSpells = clonedSpellLinks,
                SystemSkills = clonedSkillLinks,
                SystemMaps = source.SystemMaps
                    .Select(m => new SystemMapGroup { MapGroupId = m.MapGroupId })
                    .ToList()
            };

            _context.Systems.Add(clonedSystem);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var result = await _context.Systems
                .Include(s => s.SystemRaces)
                .Include(s => s.SystemItems)
                .Include(s => s.SystemSpells)
                .Include(s => s.SystemSkills)
                .Include(s => s.SystemMaps)
                .FirstOrDefaultAsync(s => s.Id == clonedSystem.Id);

            return Ok(result);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSystem(int id)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var system = await _context.Systems.FindAsync(id);
        if (system == null) return NotFound();
        if (system.IsGlobal || system.CreatedBy != userId) return Forbid();

        _context.Systems.Remove(system);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
