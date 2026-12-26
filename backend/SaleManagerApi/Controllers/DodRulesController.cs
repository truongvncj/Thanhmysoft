using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Models;
using SaleManagerApi.Services;

namespace SaleManagerApi.Controllers;

public class UpsertDodStatusConfigRequest
{
    public string LevelCode { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public string Label { get; set; } = string.Empty;
    public string? ShortLabel { get; set; }
    public string BgColor { get; set; } = "#00B050";
    public string TextColor { get; set; } = "#FFFFFF";
    public string? DefinitionVi { get; set; }
    public string? DefinitionEn { get; set; }
    public List<string>? ActionsVi { get; set; }
    public List<string>? ProposalOptions { get; set; }
    public string? DefaultLabelText { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class DodRulesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly DodCalculationService _dodService;

    public DodRulesController(AppDbContext context, DodCalculationService dodService)
    {
        _context = context;
        _dodService = dodService;
    }

    [HttpGet("Metadata")]
    public async Task<ActionResult<IEnumerable<DodLevelDefinition>>> GetMetadata()
    {
        var defs = await _dodService.GetDefinitionsFromDbAsync(_context);
        return Ok(defs);
    }

    [HttpPost("StatusConfigs")]
    public async Task<ActionResult<DodLevelDefinition>> CreateStatusConfig([FromBody] UpsertDodStatusConfigRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Label))
            return BadRequest("Vui lòng nhập tên hiển thị mức DOD.");

        var code = string.IsNullOrWhiteSpace(req.LevelCode)
            ? "CUSTOM_" + DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            : req.LevelCode.Trim().ToUpperInvariant().Replace(' ', '_');

        bool exists = await _context.DodStatusConfigs.AnyAsync(c => c.LevelCode.ToLower() == code.ToLower());
        if (exists)
            return Conflict($"Mã mức DOD '{code}' đã tồn tại.");

        int nextOrder = req.DisplayOrder > 0
            ? req.DisplayOrder
            : ((await _context.DodStatusConfigs.MaxAsync(c => (int?)c.DisplayOrder)) ?? 0) + 1;

        var entity = new DodStatusConfig
        {
            LevelCode = code,
            DisplayOrder = nextOrder,
            Label = req.Label.Trim(),
            ShortLabel = string.IsNullOrWhiteSpace(req.ShortLabel) ? req.Label.Trim() : req.ShortLabel.Trim(),
            BgColor = string.IsNullOrWhiteSpace(req.BgColor) ? "#00B050" : req.BgColor.Trim(),
            TextColor = string.IsNullOrWhiteSpace(req.TextColor) ? "#FFFFFF" : req.TextColor.Trim(),
            DefinitionVi = req.DefinitionVi?.Trim(),
            DefinitionEn = req.DefinitionEn?.Trim(),
            ActionsViJson = JsonSerializer.Serialize((req.ActionsVi ?? new()).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList()),
            ProposalOptionsJson = JsonSerializer.Serialize((req.ProposalOptions ?? new()).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList()),
            DefaultLabelText = string.IsNullOrWhiteSpace(req.DefaultLabelText) ? (req.ShortLabel?.Trim() ?? req.Label.Trim()) : req.DefaultLabelText.Trim(),
            UpdatedAt = DateTime.UtcNow
        };

        _context.DodStatusConfigs.Add(entity);
        await _context.SaveChangesAsync();
        return Ok(_dodService.MapConfigToDefinition(entity));
    }

    [HttpPut("StatusConfigs/{id}")]
    public async Task<ActionResult<DodLevelDefinition>> UpdateStatusConfig(int id, [FromBody] UpsertDodStatusConfigRequest req)
    {
        var entity = await _context.DodStatusConfigs.FindAsync(id);
        if (entity == null) return NotFound();

        if (!string.IsNullOrWhiteSpace(req.LevelCode))
        {
            var newCode = req.LevelCode.Trim().ToUpperInvariant().Replace(' ', '_');
            bool dup = await _context.DodStatusConfigs.AnyAsync(c => c.Id != id && c.LevelCode.ToLower() == newCode.ToLower());
            if (dup) return Conflict($"Mã mức DOD '{newCode}' đã tồn tại.");
            entity.LevelCode = newCode;
        }

        if (req.DisplayOrder > 0) entity.DisplayOrder = req.DisplayOrder;
        if (!string.IsNullOrWhiteSpace(req.Label)) entity.Label = req.Label.Trim();
        entity.ShortLabel = string.IsNullOrWhiteSpace(req.ShortLabel) ? entity.Label : req.ShortLabel.Trim();
        entity.BgColor = string.IsNullOrWhiteSpace(req.BgColor) ? entity.BgColor : req.BgColor.Trim();
        entity.TextColor = string.IsNullOrWhiteSpace(req.TextColor) ? entity.TextColor : req.TextColor.Trim();
        entity.DefinitionVi = req.DefinitionVi?.Trim();
        entity.DefinitionEn = req.DefinitionEn?.Trim();
        entity.ActionsViJson = JsonSerializer.Serialize((req.ActionsVi ?? new()).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList());
        entity.ProposalOptionsJson = JsonSerializer.Serialize((req.ProposalOptions ?? new()).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList());
        entity.DefaultLabelText = string.IsNullOrWhiteSpace(req.DefaultLabelText) ? entity.ShortLabel : req.DefaultLabelText.Trim();
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(_dodService.MapConfigToDefinition(entity));
    }

    [HttpDelete("StatusConfigs/{id}")]
    public async Task<IActionResult> DeleteStatusConfig(int id)
    {
        var entity = await _context.DodStatusConfigs.FindAsync(id);
        if (entity == null) return NotFound();

        _context.DodStatusConfigs.Remove(entity);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("StatusConfigs/SeedDefaults")]
    public async Task<IActionResult> SeedDefaultStatusConfigs()
    {
        var count = await _dodService.SeedDefaultStatusConfigsIfEmptyAsync(_context, forceUpsert: true);
        return Ok(new { seededCount = count, message = $"Đã khôi phục {count} quy định màu sắc & hành động DOD mặc định." });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DodRule>>> GetDodRules([FromQuery] string? search = null)
    {
        var query = _context.DodRules.AsNoTracking().Where(r => r.RuleScope == "GROUP");

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(r =>
                r.RuleName.ToLower().Contains(term) ||
                (r.PackType != null && r.PackType.ToLower().Contains(term)) ||
                (r.PackSize != null && r.PackSize.ToLower().Contains(term)));
        }

        return await query
            .OrderBy(r => r.Id)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DodRule>> GetDodRule(int id)
    {
        var rule = await _context.DodRules.FindAsync(id);
        if (rule == null) return NotFound();
        return rule;
    }

    [HttpPost]
    public async Task<ActionResult<DodRule>> CreateDodRule([FromBody] DodRule rule)
    {
        rule.RuleScope = "GROUP";
        rule.MaSanPham = null;
        rule.RuleName = (rule.RuleName ?? string.Empty).Trim();
        rule.PackType = string.IsNullOrWhiteSpace(rule.PackType) ? null : rule.PackType.Trim();
        rule.PackSize = string.IsNullOrWhiteSpace(rule.PackSize) ? null : rule.PackSize.Trim();
        rule.NewFocusDays = null;
        rule.Note = string.IsNullOrWhiteSpace(rule.Note) ? null : rule.Note.Trim();

        if (string.IsNullOrWhiteSpace(rule.RuleName))
        {
            return BadRequest("Vui lòng nhập tên nhóm DOD RULE.");
        }

        rule.CreatedAt = DateTime.UtcNow;
        rule.UpdatedAt = DateTime.UtcNow;
        _context.DodRules.Add(rule);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDodRule), new { id = rule.Id }, rule);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDodRule(int id, [FromBody] DodRule rule)
    {
        var existing = await _context.DodRules.FindAsync(id);
        if (existing == null) return NotFound();

        existing.RuleScope = "GROUP";
        existing.MaSanPham = null;
        existing.RuleName = string.IsNullOrWhiteSpace(rule.RuleName) ? existing.RuleName : rule.RuleName.Trim();
        existing.PackType = string.IsNullOrWhiteSpace(rule.PackType) ? null : rule.PackType.Trim();
        existing.PackSize = string.IsNullOrWhiteSpace(rule.PackSize) ? null : rule.PackSize.Trim();
        existing.ShelfLifeDays = rule.ShelfLifeDays;
        existing.DurabilityDays = rule.DurabilityDays;
        existing.NormalDays = rule.NormalDays;
        existing.FocusDays = rule.FocusDays;
        existing.NewFocusDays = null;
        existing.ClearanceDays = rule.ClearanceDays;
        existing.DisposalDays = rule.DisposalDays;
        existing.Note = string.IsNullOrWhiteSpace(rule.Note) ? null : rule.Note.Trim();
        existing.IsActive = rule.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDodRule(int id)
    {
        var existing = await _context.DodRules.FindAsync(id);
        if (existing == null) return NotFound();

        _context.DodRules.Remove(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("BulkUpsert")]
    public async Task<IActionResult> BulkUpsert([FromBody] List<DodRule> items)
    {
        if (items == null || items.Count == 0)
            return BadRequest("Danh sách DOD Rule trống.");

        var existing = await _context.DodRules.Where(r => r.RuleScope == "GROUP").ToListAsync();
        int inserted = 0;
        int updated = 0;
        var now = DateTime.UtcNow;

        foreach (var item in items)
        {
            var ruleName = (item.RuleName ?? string.Empty).Trim();
            var packType = string.IsNullOrWhiteSpace(item.PackType) ? null : item.PackType.Trim();
            var packSize = string.IsNullOrWhiteSpace(item.PackSize) ? null : item.PackSize.Trim();

            if (string.IsNullOrWhiteSpace(ruleName))
                continue;

            var match = existing.FirstOrDefault(e =>
                string.Equals(e.RuleName.Trim(), ruleName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(e.PackType?.Trim(), packType, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(e.PackSize?.Trim(), packSize, StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                match.RuleName = ruleName;
                match.PackType = packType;
                match.PackSize = packSize;
                match.ShelfLifeDays = item.ShelfLifeDays;
                match.DurabilityDays = item.DurabilityDays;
                match.NormalDays = item.NormalDays;
                match.FocusDays = item.FocusDays;
                match.NewFocusDays = null;
                match.ClearanceDays = item.ClearanceDays;
                match.DisposalDays = item.DisposalDays;
                match.Note = string.IsNullOrWhiteSpace(item.Note) ? match.Note : item.Note.Trim();
                match.IsActive = item.IsActive;
                match.UpdatedAt = now;
                updated++;
            }
            else
            {
                var entity = new DodRule
                {
                    RuleScope = "GROUP",
                    MaSanPham = null,
                    RuleName = ruleName,
                    PackType = packType,
                    PackSize = packSize,
                    ShelfLifeDays = item.ShelfLifeDays,
                    DurabilityDays = item.DurabilityDays,
                    NormalDays = item.NormalDays,
                    FocusDays = item.FocusDays,
                    NewFocusDays = null,
                    ClearanceDays = item.ClearanceDays,
                    DisposalDays = item.DisposalDays,
                    Note = string.IsNullOrWhiteSpace(item.Note) ? null : item.Note.Trim(),
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                _context.DodRules.Add(entity);
                existing.Add(entity);
                inserted++;
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { inserted, updated, total = inserted + updated });
    }

    [HttpPost("SeedDefaults")]
    public async Task<IActionResult> SeedDefaults([FromQuery] bool force = true)
    {
        var count = await _dodService.SeedDefaultRulesIfEmptyAsync(_context, forceUpsert: force);
        return Ok(new { seededCount = count, message = $"Đã nạp/cập nhật {count} quy chuẩn DOD mặc định." });
    }
}
