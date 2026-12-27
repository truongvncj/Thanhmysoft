using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Models;
using SaleManagerApi.Services;

namespace SaleManagerApi.Controllers;

public class DodInventoryItemDto
{
    public int TonKhoHienTaiId { get; set; }
    public int KhohangId { get; set; }
    public string? ViTri { get; set; }
    public string? MaHang { get; set; }
    public string? TenSanPham { get; set; }
    public string? LoaiHang { get; set; }
    public DateTime? NgaySanXuat { get; set; }
    public DateTime? HanSuDung { get; set; }
    public int? ShelfLifeDays { get; set; }
    public int? SoLuongPalletChan { get; set; }
    public int? SoThungLe { get; set; }
    public int? DinhLuong { get; set; }
    public int? Tong { get; set; }
    public string? DonViTinh { get; set; }
    public string? GhiChuKho { get; set; }

    // Computed DOD fields
    public string DodLevel { get; set; } = "UNKNOWN";
    public string TrangThaiDOD { get; set; } = "Chưa có Date";
    public string V101Status { get; set; } = string.Empty;
    public string BgColor { get; set; } = "#E2E8F0";
    public string TextColor { get; set; } = "#475569";
    public int? AgeDays { get; set; }
    public int? RemainingDays { get; set; }
    public double? RemainingPercent { get; set; }
    public DateTime? NormalCutoffDate { get; set; }
    public DateTime? FocusCutoffDate { get; set; }
    public DateTime? ClearanceCutoffDate { get; set; }
    public DateTime? DisposalCutoffDate { get; set; }
    public int? NormalDays { get; set; }
    public int? FocusDays { get; set; }
    public int? ClearanceDays { get; set; }
    public int? DisposalDays { get; set; }
    public int? MatchedRuleId { get; set; }
    public string? MatchedRuleName { get; set; }
    public string? MatchedRuleScope { get; set; }
    public string? PackType { get; set; }
    public string? PackSize { get; set; }
    public List<string> RecommendedActions { get; set; } = new();

    // Linked DodAction state
    public int? DodActionId { get; set; }
    public bool IsMarked { get; set; }
    public string? NhanDod { get; set; }
    public DateTime? MarkedAt { get; set; }
    public string? MarkedBy { get; set; }
    public List<string> CompletedSteps { get; set; } = new();
    public string? LoaiDeXuat { get; set; }
    public string? NoiDungDeXuat { get; set; }
    public string TrangThaiXuLy { get; set; } = "Chờ xử lý";
    public string? NguoiThucHien { get; set; }
    public string? NguoiDuyet { get; set; }
    public DateTime? NgayDuyet { get; set; }
    public string? GhiChuAction { get; set; }
    public DateTime? ActionUpdatedAt { get; set; }
}

public class UpsertDodActionRequest
{
    public int? Id { get; set; }
    public int? TonKhoHienTaiId { get; set; }
    public int KhohangId { get; set; }
    public string? ViTri { get; set; }
    public string MaHang { get; set; } = string.Empty;
    public string? TenSanPham { get; set; }
    public DateTime? NgaySanXuat { get; set; }
    public DateTime? HanSuDung { get; set; }
    public int SoLuongTon { get; set; }
    public int? SoPalletChan { get; set; }
    public int? SoThungLe { get; set; }
    public string? DodLevel { get; set; }
    public string? TrangThaiDOD { get; set; }
    public bool IsMarked { get; set; }
    public string? NhanDod { get; set; }
    public List<string>? CompletedSteps { get; set; }
    public string? LoaiDeXuat { get; set; }
    public string? NoiDungDeXuat { get; set; }
    public string? TrangThaiXuLy { get; set; }
    public string? NguoiThucHien { get; set; }
    public string? NguoiDuyet { get; set; }
    public string? GhiChu { get; set; }
}

public class BulkDodActionRequest
{
    public int KhohangId { get; set; }
    public List<int> TonKhoHienTaiIds { get; set; } = new();
    public bool? IsMarked { get; set; }
    public string? NhanDod { get; set; }
    public string? LoaiDeXuat { get; set; }
    public string? NoiDungDeXuat { get; set; }
    public string? TrangThaiXuLy { get; set; }
    public string? NguoiThucHien { get; set; }
    public string? GhiChu { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class DodActionsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly DodCalculationService _dodService;

    public DodActionsController(AppDbContext context, DodCalculationService dodService)
    {
        _context = context;
        _dodService = dodService;
    }

    private static bool IsVoOrPallet(string? loaiHang, Sanpham? prod)
    {
        if (!string.IsNullOrWhiteSpace(loaiHang)
            && (loaiHang.Contains("vỏ", StringComparison.OrdinalIgnoreCase)
                || loaiHang.Contains("pallet", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        if (prod != null && !string.IsNullOrWhiteSpace(prod.LoaiSanPham))
        {
            return !string.Equals(prod.LoaiSanPham, "Thành phẩm", StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    [HttpGet("Inventory/{khohangId}")]
    public async Task<ActionResult<IEnumerable<DodInventoryItemDto>>> GetDodInventory(
        int khohangId,
        [FromQuery] DateTime? reportDate = null,
        [FromQuery] string? loaiHang = "Thành phẩm")
    {
        // Báo cáo DOD chỉ theo dõi Thành phẩm (không theo dõi Vỏ và Pallet)
        var query = _context.TonKhoHienTais
            .AsNoTracking()
            .Where(t => t.KhohangId == khohangId
                     && (t.SoLuongPalletChan > 0 || t.SoThungLe > 0 || t.Tong > 0)
                     && (string.IsNullOrEmpty(t.LoaiHang) || t.LoaiHang == "Thành phẩm"));

        var tonKhoList = await query.ToListAsync();
        var activeRules = await _context.DodRules.AsNoTracking().Where(r => r.IsActive).ToListAsync();
        var statusDefs = await _dodService.GetDefinitionsFromDbAsync(_context);

        var productCodes = tonKhoList
            .Where(t => !string.IsNullOrWhiteSpace(t.MaHang))
            .Select(t => t.MaHang!)
            .Distinct()
            .ToList();

        var productsByCode = new Dictionary<string, Sanpham>(StringComparer.OrdinalIgnoreCase);
        if (productCodes.Any())
        {
            var products = await _context.Sanphams
                .AsNoTracking()
                .Where(p => productCodes.Contains(p.MaSanPham))
                .ToListAsync();

            foreach (var g in products.GroupBy(p => p.MaSanPham))
            {
                productsByCode[g.Key] = g.FirstOrDefault(p => p.KhohangId == khohangId) ?? g.First();
            }
        }

        var tonKhoIds = tonKhoList.Select(t => t.Id).ToList();
        var existingActions = await _context.DodActions
            .AsNoTracking()
            .Where(a => a.KhohangId == khohangId && a.TonKhoHienTaiId != null && tonKhoIds.Contains(a.TonKhoHienTaiId.Value))
            .OrderByDescending(a => a.UpdatedAt)
            .ToListAsync();

        var latestActionByTonKhoId = existingActions
            .GroupBy(a => a.TonKhoHienTaiId!.Value)
            .ToDictionary(g => g.Key, g => g.First());

        var refDate = reportDate?.Date ?? DodCalculationService.GetVietnamToday();
        var results = new List<DodInventoryItemDto>(tonKhoList.Count);

        foreach (var tk in tonKhoList)
        {
            Sanpham? prod = null;
            if (!string.IsNullOrWhiteSpace(tk.MaHang))
            {
                productsByCode.TryGetValue(tk.MaHang, out prod);
            }

            // Loại bỏ hoàn toàn Vỏ và Pallet dựa theo danh mục sản phẩm & loại hàng
            if (IsVoOrPallet(tk.LoaiHang, prod))
            {
                continue;
            }

            var tenSp = !string.IsNullOrWhiteSpace(tk.TenSanPham) ? tk.TenSanPham : prod?.TenSanPham;
            var calc = _dodService.Calculate(tk.MaHang, tenSp, tk.NgaySanXuat, tk.HanSuDung, prod?.ShelfLife, activeRules, refDate, prod?.DodRuleId, statusDefs, prod?.PackType, prod?.PackSize);
            latestActionByTonKhoId.TryGetValue(tk.Id, out var act);

            var steps = new List<string>();
            if (!string.IsNullOrWhiteSpace(act?.ChecklistJson))
            {
                try
                {
                    steps = JsonSerializer.Deserialize<List<string>>(act.ChecklistJson) ?? new List<string>();
                }
                catch
                {
                    steps = new List<string>();
                }
            }

            results.Add(new DodInventoryItemDto
            {
                TonKhoHienTaiId = tk.Id,
                KhohangId = tk.KhohangId,
                ViTri = tk.ViTri,
                MaHang = tk.MaHang,
                TenSanPham = tenSp,
                LoaiHang = string.IsNullOrWhiteSpace(tk.LoaiHang) ? "Thành phẩm" : tk.LoaiHang,
                NgaySanXuat = calc.NgaySanXuat ?? tk.NgaySanXuat,
                HanSuDung = calc.HanSuDung ?? tk.HanSuDung,
                ShelfLifeDays = calc.ShelfLifeDays ?? prod?.ShelfLife,
                SoLuongPalletChan = tk.SoLuongPalletChan,
                SoThungLe = tk.SoThungLe,
                DinhLuong = tk.DinhLuong ?? prod?.DinhLuong,
                Tong = tk.Tong,
                DonViTinh = prod?.DonViTinh,
                GhiChuKho = tk.GhiChu,
                DodLevel = calc.DodLevel,
                TrangThaiDOD = calc.TrangThaiDOD,
                V101Status = calc.V101Status,
                BgColor = calc.BgColor,
                TextColor = calc.TextColor,
                AgeDays = calc.AgeDays,
                RemainingDays = calc.RemainingDays,
                RemainingPercent = calc.RemainingPercent,
                NormalCutoffDate = calc.NormalCutoffDate,
                FocusCutoffDate = calc.FocusCutoffDate,
                ClearanceCutoffDate = calc.ClearanceCutoffDate,
                DisposalCutoffDate = calc.DisposalCutoffDate,
                NormalDays = calc.NormalDays,
                FocusDays = calc.FocusDays,
                ClearanceDays = calc.ClearanceDays,
                DisposalDays = calc.DisposalDays,
                MatchedRuleId = calc.MatchedRuleId,
                MatchedRuleName = calc.MatchedRuleName,
                MatchedRuleScope = calc.MatchedRuleScope,
                PackType = calc.PackType,
                PackSize = calc.PackSize,
                RecommendedActions = calc.RecommendedActions,
                DodActionId = act?.Id,
                IsMarked = act?.IsMarked ?? false,
                NhanDod = act?.NhanDod,
                MarkedAt = act?.MarkedAt,
                MarkedBy = act?.MarkedBy,
                CompletedSteps = steps,
                LoaiDeXuat = act?.LoaiDeXuat,
                NoiDungDeXuat = act?.NoiDungDeXuat,
                TrangThaiXuLy = act?.TrangThaiXuLy ?? "Chờ xử lý",
                NguoiThucHien = act?.NguoiThucHien,
                NguoiDuyet = act?.NguoiDuyet,
                NgayDuyet = act?.NgayDuyet,
                GhiChuAction = act?.GhiChu,
                ActionUpdatedAt = act?.UpdatedAt
            });
        }

        // Sort by urgency: WRITE_OFF -> DISPOSAL -> CLEARANCE -> FOCUS -> NORMAL -> UNKNOWN, then earliest HSD
        int LevelOrder(string lvl) => lvl switch
        {
            "WRITE_OFF" => 0,
            "DISPOSAL" => 1,
            "CLEARANCE" => 2,
            "FOCUS" => 3,
            "NORMAL" => 4,
            _ => 5
        };

        return results
            .OrderBy(r => LevelOrder(r.DodLevel))
            .ThenBy(r => r.HanSuDung ?? DateTime.MaxValue)
            .ThenBy(r => r.ViTri)
            .ToList();
    }

    [HttpGet("History/{khohangId}")]
    public async Task<ActionResult<IEnumerable<DodAction>>> GetActionHistory(int khohangId)
    {
        var history = await _context.DodActions
            .AsNoTracking()
            .Where(a => a.KhohangId == khohangId)
            .OrderByDescending(a => a.UpdatedAt)
            .Take(500)
            .ToListAsync();

        var codes = history
            .Where(h => !string.IsNullOrWhiteSpace(h.MaHang))
            .Select(h => h.MaHang)
            .Distinct()
            .ToList();

        if (!codes.Any()) return history;

        var products = await _context.Sanphams
            .AsNoTracking()
            .Where(p => codes.Contains(p.MaSanPham))
            .ToListAsync();

        var prodMap = products
            .GroupBy(p => p.MaSanPham)
            .ToDictionary(
                g => g.Key,
                g => g.FirstOrDefault(p => p.KhohangId == khohangId) ?? g.First(),
                StringComparer.OrdinalIgnoreCase);

        return history
            .Where(h =>
            {
                prodMap.TryGetValue(h.MaHang, out var prod);
                return !IsVoOrPallet(null, prod);
            })
            .ToList();
    }

    [HttpPost("Upsert")]
    public async Task<ActionResult<DodAction>> UpsertAction([FromBody] UpsertDodActionRequest req)
    {
        if (req.KhohangId <= 0 || string.IsNullOrWhiteSpace(req.MaHang))
        {
            return BadRequest("Thiếu thông tin Kho hàng hoặc Mã hàng.");
        }

        DodAction? entity = null;
        if (req.Id.HasValue && req.Id.Value > 0)
        {
            entity = await _context.DodActions.FindAsync(req.Id.Value);
        }
        else if (req.TonKhoHienTaiId.HasValue && req.TonKhoHienTaiId.Value > 0)
        {
            entity = await _context.DodActions
                .Where(a => a.TonKhoHienTaiId == req.TonKhoHienTaiId.Value && a.KhohangId == req.KhohangId)
                .OrderByDescending(a => a.UpdatedAt)
                .FirstOrDefaultAsync();
        }

        var now = DateTime.UtcNow;
        var level = string.IsNullOrWhiteSpace(req.DodLevel) ? "NORMAL" : req.DodLevel.Trim().ToUpperInvariant();
        var def = _dodService.GetDefinition(level);
        var checklistJson = req.CompletedSteps != null
            ? JsonSerializer.Serialize(req.CompletedSteps)
            : "[]";

        // Auto-infer workflow status if not explicitly set
        var status = string.IsNullOrWhiteSpace(req.TrangThaiXuLy) ? null : req.TrangThaiXuLy.Trim();
        if (string.IsNullOrEmpty(status) || status == "Chờ xử lý")
        {
            if (!string.IsNullOrWhiteSpace(req.NoiDungDeXuat) || !string.IsNullOrWhiteSpace(req.LoaiDeXuat))
                status = "Đã đề xuất";
            else if (req.IsMarked)
                status = "Đã đánh dấu";
            else
                status = "Chờ xử lý";
        }

        if (entity == null)
        {
            entity = new DodAction
            {
                TonKhoHienTaiId = req.TonKhoHienTaiId,
                KhohangId = req.KhohangId,
                ViTri = req.ViTri?.Trim(),
                MaHang = req.MaHang.Trim(),
                TenSanPham = req.TenSanPham?.Trim(),
                NgaySanXuat = req.NgaySanXuat,
                HanSuDung = req.HanSuDung,
                SoLuongTon = req.SoLuongTon,
                SoPalletChan = req.SoPalletChan,
                SoThungLe = req.SoThungLe,
                DodLevel = level,
                TrangThaiDOD = string.IsNullOrWhiteSpace(req.TrangThaiDOD) ? def.Label : req.TrangThaiDOD.Trim(),
                IsMarked = req.IsMarked,
                NhanDod = req.IsMarked ? (string.IsNullOrWhiteSpace(req.NhanDod) ? def.DefaultLabelText : req.NhanDod.Trim()) : null,
                MarkedAt = req.IsMarked ? now : null,
                MarkedBy = req.IsMarked ? req.NguoiThucHien?.Trim() : null,
                ChecklistJson = checklistJson,
                LoaiDeXuat = string.IsNullOrWhiteSpace(req.LoaiDeXuat) ? null : req.LoaiDeXuat.Trim(),
                NoiDungDeXuat = string.IsNullOrWhiteSpace(req.NoiDungDeXuat) ? null : req.NoiDungDeXuat.Trim(),
                TrangThaiXuLy = status,
                NguoiThucHien = string.IsNullOrWhiteSpace(req.NguoiThucHien) ? null : req.NguoiThucHien.Trim(),
                NguoiDuyet = string.IsNullOrWhiteSpace(req.NguoiDuyet) ? null : req.NguoiDuyet.Trim(),
                NgayDuyet = (status == "Đã duyệt" || status == "Hoàn tất") ? now : null,
                GhiChu = string.IsNullOrWhiteSpace(req.GhiChu) ? null : req.GhiChu.Trim(),
                CreatedAt = now,
                UpdatedAt = now
            };
            _context.DodActions.Add(entity);
        }
        else
        {
            bool wasMarked = entity.IsMarked;
            entity.ViTri = req.ViTri?.Trim() ?? entity.ViTri;
            entity.TenSanPham = req.TenSanPham?.Trim() ?? entity.TenSanPham;
            entity.NgaySanXuat = req.NgaySanXuat ?? entity.NgaySanXuat;
            entity.HanSuDung = req.HanSuDung ?? entity.HanSuDung;
            entity.SoLuongTon = req.SoLuongTon;
            entity.SoPalletChan = req.SoPalletChan;
            entity.SoThungLe = req.SoThungLe;
            entity.DodLevel = level;
            entity.TrangThaiDOD = string.IsNullOrWhiteSpace(req.TrangThaiDOD) ? def.Label : req.TrangThaiDOD.Trim();
            entity.IsMarked = req.IsMarked;
            if (req.IsMarked)
            {
                entity.NhanDod = string.IsNullOrWhiteSpace(req.NhanDod) ? def.DefaultLabelText : req.NhanDod.Trim();
                if (!wasMarked)
                {
                    entity.MarkedAt = now;
                    entity.MarkedBy = req.NguoiThucHien?.Trim();
                }
            }
            else
            {
                entity.NhanDod = null;
                entity.MarkedAt = null;
                entity.MarkedBy = null;
            }
            entity.ChecklistJson = checklistJson;
            entity.LoaiDeXuat = string.IsNullOrWhiteSpace(req.LoaiDeXuat) ? null : req.LoaiDeXuat.Trim();
            entity.NoiDungDeXuat = string.IsNullOrWhiteSpace(req.NoiDungDeXuat) ? null : req.NoiDungDeXuat.Trim();
            entity.TrangThaiXuLy = status;
            if (!string.IsNullOrWhiteSpace(req.NguoiThucHien))
                entity.NguoiThucHien = req.NguoiThucHien.Trim();
            if (!string.IsNullOrWhiteSpace(req.NguoiDuyet))
                entity.NguoiDuyet = req.NguoiDuyet.Trim();
            if ((status == "Đã duyệt" || status == "Hoàn tất") && !entity.NgayDuyet.HasValue)
                entity.NgayDuyet = now;
            entity.GhiChu = string.IsNullOrWhiteSpace(req.GhiChu) ? null : req.GhiChu.Trim();
            entity.UpdatedAt = now;
        }

        // Sync computed TrangThaiDOD back onto TonKhoHienTai record if linked
        if (req.TonKhoHienTaiId.HasValue && req.TonKhoHienTaiId.Value > 0)
        {
            var tk = await _context.TonKhoHienTais.FindAsync(req.TonKhoHienTaiId.Value);
            if (tk != null)
            {
                tk.TrangThaiDOD = entity.TrangThaiDOD;
            }
        }

        await _context.SaveChangesAsync();
        return Ok(entity);
    }

    [HttpPost("BulkAction")]
    public async Task<IActionResult> BulkAction([FromBody] BulkDodActionRequest req)
    {
        if (req.KhohangId <= 0 || req.TonKhoHienTaiIds == null || req.TonKhoHienTaiIds.Count == 0)
            return BadRequest("Vui lòng chọn ít nhất một lô hàng để thao tác.");

        var tonKhos = await _context.TonKhoHienTais
            .Where(t => t.KhohangId == req.KhohangId && req.TonKhoHienTaiIds.Contains(t.Id))
            .ToListAsync();

        var activeRules = await _context.DodRules.AsNoTracking().Where(r => r.IsActive).ToListAsync();
        var statusDefs = await _dodService.GetDefinitionsFromDbAsync(_context);
        var codes = tonKhos.Where(t => !string.IsNullOrWhiteSpace(t.MaHang)).Select(t => t.MaHang!).Distinct().ToList();
        var products = await _context.Sanphams.AsNoTracking().Where(p => codes.Contains(p.MaSanPham)).ToListAsync();
        var prodMap = products.GroupBy(p => p.MaSanPham)
            .ToDictionary(g => g.Key, g => g.FirstOrDefault(p => p.KhohangId == req.KhohangId) ?? g.First(), StringComparer.OrdinalIgnoreCase);

        var existingActions = await _context.DodActions
            .Where(a => a.KhohangId == req.KhohangId && a.TonKhoHienTaiId != null && req.TonKhoHienTaiIds.Contains(a.TonKhoHienTaiId.Value))
            .ToListAsync();

        var now = DateTime.UtcNow;
        int processed = 0;

        foreach (var tk in tonKhos)
        {
            Sanpham? prod = null;
            if (!string.IsNullOrWhiteSpace(tk.MaHang)) prodMap.TryGetValue(tk.MaHang, out prod);
            var calc = _dodService.Calculate(tk.MaHang, tk.TenSanPham ?? prod?.TenSanPham, tk.NgaySanXuat, tk.HanSuDung, prod?.ShelfLife, activeRules, null, prod?.DodRuleId, statusDefs, prod?.PackType, prod?.PackSize);
            var def = _dodService.GetDefinition(calc.DodLevel, statusDefs);

            var act = existingActions
                .Where(a => a.TonKhoHienTaiId == tk.Id)
                .OrderByDescending(a => a.UpdatedAt)
                .FirstOrDefault();

            if (act == null)
            {
                act = new DodAction
                {
                    TonKhoHienTaiId = tk.Id,
                    KhohangId = tk.KhohangId,
                    ViTri = tk.ViTri,
                    MaHang = tk.MaHang ?? string.Empty,
                    TenSanPham = tk.TenSanPham ?? prod?.TenSanPham,
                    NgaySanXuat = tk.NgaySanXuat,
                    HanSuDung = tk.HanSuDung,
                    SoLuongTon = tk.Tong ?? 0,
                    SoPalletChan = tk.SoLuongPalletChan,
                    SoThungLe = tk.SoThungLe,
                    CreatedAt = now
                };
                _context.DodActions.Add(act);
            }

            act.DodLevel = calc.DodLevel;
            act.TrangThaiDOD = calc.TrangThaiDOD;

            if (req.IsMarked.HasValue)
            {
                act.IsMarked = req.IsMarked.Value;
                if (req.IsMarked.Value)
                {
                    act.NhanDod = string.IsNullOrWhiteSpace(req.NhanDod) ? def.DefaultLabelText : req.NhanDod.Trim();
                    act.MarkedAt = now;
                    act.MarkedBy = req.NguoiThucHien?.Trim();
                }
                else
                {
                    act.NhanDod = null;
                    act.MarkedAt = null;
                    act.MarkedBy = null;
                }
            }

            if (!string.IsNullOrWhiteSpace(req.LoaiDeXuat))
                act.LoaiDeXuat = req.LoaiDeXuat.Trim();
            if (!string.IsNullOrWhiteSpace(req.NoiDungDeXuat))
                act.NoiDungDeXuat = req.NoiDungDeXuat.Trim();
            if (!string.IsNullOrWhiteSpace(req.GhiChu))
                act.GhiChu = req.GhiChu.Trim();
            if (!string.IsNullOrWhiteSpace(req.NguoiThucHien))
                act.NguoiThucHien = req.NguoiThucHien.Trim();

            if (!string.IsNullOrWhiteSpace(req.TrangThaiXuLy))
            {
                act.TrangThaiXuLy = req.TrangThaiXuLy.Trim();
            }
            else if (!string.IsNullOrWhiteSpace(act.NoiDungDeXuat) || !string.IsNullOrWhiteSpace(act.LoaiDeXuat))
            {
                act.TrangThaiXuLy = "Đã đề xuất";
            }
            else if (act.IsMarked)
            {
                act.TrangThaiXuLy = "Đã đánh dấu";
            }

            act.UpdatedAt = now;
            tk.TrangThaiDOD = calc.TrangThaiDOD;
            processed++;
        }

        await _context.SaveChangesAsync();
        return Ok(new { processed });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAction(int id)
    {
        var existing = await _context.DodActions.FindAsync(id);
        if (existing == null) return NotFound();

        _context.DodActions.Remove(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
