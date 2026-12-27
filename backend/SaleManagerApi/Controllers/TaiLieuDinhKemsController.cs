using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Models;

namespace SaleManagerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaiLieuDinhKemsController : ControllerBase
{
    private readonly AppDbContext _context;

    private const long MaxFileSizeBytes = 20 * 1024 * 1024; // 20 MB per file

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp", ".heic", ".heif", ".pdf"
    };

    public TaiLieuDinhKemsController(AppDbContext context)
    {
        _context = context;
    }

    private static bool IsAllowedFile(IFormFile file, out string resolvedContentType)
    {
        var ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
        var contentType = (file.ContentType ?? string.Empty).Trim().ToLowerInvariant();

        bool isImageMime = contentType.StartsWith("image/");
        bool isPdfMime = contentType == "application/pdf";
        bool hasAllowedExt = AllowedExtensions.Contains(ext);

        if (!isImageMime && !isPdfMime && !hasAllowedExt)
        {
            resolvedContentType = string.Empty;
            return false;
        }

        if (!string.IsNullOrEmpty(contentType) && contentType != "application/octet-stream")
        {
            resolvedContentType = contentType;
        }
        else
        {
            resolvedContentType = ext switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".bmp" => "image/bmp",
                ".heic" => "image/heic",
                ".heif" => "image/heif",
                _ => "image/jpeg"
            };
        }

        return true;
    }

    [HttpPost("upload")]
    [RequestSizeLimit(104_857_600)] // 100 MB total
    [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
    public async Task<IActionResult> Upload(
        [FromForm] Guid danhsachxetrongkhoId,
        [FromForm] string? loaiChungTu,
        [FromForm] string? soChungTu,
        [FromForm] string? userDinhKem,
        [FromForm] string? loaiNguoiDinhKem,
        [FromForm] string? ghiChu,
        [FromForm] List<IFormFile> files)
    {
        if (danhsachxetrongkhoId == Guid.Empty)
        {
            return BadRequest(new { message = "Thiếu mã chuyến xe (danhsachxetrongkhoId)." });
        }

        if (files == null || files.Count == 0)
        {
            return BadRequest(new { message = "Vui lòng chọn ít nhất một tệp ảnh hoặc PDF để đính kèm." });
        }

        var xe = await _context.Danhsachxetrongkhos.FindAsync(danhsachxetrongkhoId);
        if (xe == null)
        {
            return NotFound(new { message = "Không tìm thấy thông tin chuyến xe trong Danhsachxetrongkho." });
        }

        var resolvedUser = !string.IsNullOrWhiteSpace(userDinhKem)
            ? userDinhKem.Trim()
            : (!string.IsNullOrWhiteSpace(xe.TenLaiXe)
                ? (string.IsNullOrWhiteSpace(xe.MaNhanVienLaiXe) ? xe.TenLaiXe : $"{xe.TenLaiXe} ({xe.MaNhanVienLaiXe})")
                : xe.Sothe);

        var resolvedLoaiNguoi = string.Equals(loaiNguoiDinhKem?.Trim(), "NhanVien", StringComparison.OrdinalIgnoreCase)
            ? "NhanVien"
            : "LaiXe";

        var now = DateTime.UtcNow.AddHours(7);
        var savedItems = new List<TaiLieuDinhKem>();

        foreach (var file in files)
        {
            if (file.Length <= 0)
            {
                continue;
            }

            if (file.Length > MaxFileSizeBytes)
            {
                return BadRequest(new { message = $"Tệp '{file.FileName}' vượt quá dung lượng tối đa 20MB." });
            }

            if (!IsAllowedFile(file, out var resolvedContentType))
            {
                return BadRequest(new { message = $"Tệp '{file.FileName}' không hợp lệ. Chỉ chấp nhận tệp ảnh và PDF." });
            }

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var entity = new TaiLieuDinhKem
            {
                Id = Guid.NewGuid(),
                DanhsachxetrongkhoId = danhsachxetrongkhoId,
                LoaiChungTu = loaiChungTu?.Trim(),
                SoChungTu = soChungTu?.Trim(),
                TenFile = Path.GetFileName(file.FileName ?? "attachment"),
                ContentType = resolvedContentType,
                KichThuoc = file.Length,
                DuLieuFile = ms.ToArray(),
                GioDinhKem = now,
                UserDinhKem = resolvedUser,
                LoaiNguoiDinhKem = resolvedLoaiNguoi,
                GhiChu = ghiChu?.Trim()
            };

            _context.TaiLieuDinhKems.Add(entity);
            savedItems.Add(entity);
        }

        if (savedItems.Count == 0)
        {
            return BadRequest(new { message = "Không có tệp hợp lệ nào được tải lên." });
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = $"Đã đính kèm {savedItems.Count} tài liệu thành công.",
            items = savedItems.Select(x => new
            {
                x.Id,
                x.DanhsachxetrongkhoId,
                x.LoaiChungTu,
                x.SoChungTu,
                x.TenFile,
                x.ContentType,
                x.KichThuoc,
                x.GioDinhKem,
                x.UserDinhKem,
                x.LoaiNguoiDinhKem,
                x.GhiChu
            })
        });
    }

    [HttpGet("by-xe/{danhsachxetrongkhoId:guid}")]
    public async Task<IActionResult> GetByXe(Guid danhsachxetrongkhoId)
    {
        var items = await _context.TaiLieuDinhKems
            .Where(t => t.DanhsachxetrongkhoId == danhsachxetrongkhoId)
            .OrderByDescending(t => t.GioDinhKem)
            .Select(t => new
            {
                t.Id,
                t.DanhsachxetrongkhoId,
                t.LoaiChungTu,
                t.SoChungTu,
                t.TenFile,
                t.ContentType,
                t.KichThuoc,
                t.GioDinhKem,
                t.UserDinhKem,
                t.LoaiNguoiDinhKem,
                t.GhiChu
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] Guid? danhsachxetrongkhoId,
        [FromQuery] string? soChungTu,
        [FromQuery] string? sothe,
        [FromQuery] string? bienSo,
        [FromQuery] string? loaiNguoiDinhKem)
    {
        var query = _context.TaiLieuDinhKems
            .Include(t => t.Danhsachxetrongkho)
            .AsQueryable();

        if (danhsachxetrongkhoId.HasValue)
        {
            query = query.Where(t => t.DanhsachxetrongkhoId == danhsachxetrongkhoId.Value);
        }

        if (!string.IsNullOrWhiteSpace(soChungTu))
        {
            var term = soChungTu.Trim();
            query = query.Where(t => t.SoChungTu != null && EF.Functions.ILike(t.SoChungTu, $"%{term}%"));
        }

        if (!string.IsNullOrWhiteSpace(sothe))
        {
            var term = sothe.Trim();
            query = query.Where(t => t.Danhsachxetrongkho != null && t.Danhsachxetrongkho.Sothe == term);
        }

        if (!string.IsNullOrWhiteSpace(bienSo))
        {
            var term = bienSo.Trim();
            query = query.Where(t => t.Danhsachxetrongkho != null && EF.Functions.ILike(t.Danhsachxetrongkho.BienSo, $"%{term}%"));
        }

        if (!string.IsNullOrWhiteSpace(loaiNguoiDinhKem))
        {
            var term = loaiNguoiDinhKem.Trim();
            query = query.Where(t => t.LoaiNguoiDinhKem == term);
        }

        var items = await query
            .OrderByDescending(t => t.GioDinhKem)
            .Take(200)
            .Select(t => new
            {
                t.Id,
                t.DanhsachxetrongkhoId,
                t.LoaiChungTu,
                t.SoChungTu,
                t.TenFile,
                t.ContentType,
                t.KichThuoc,
                t.GioDinhKem,
                t.UserDinhKem,
                t.LoaiNguoiDinhKem,
                t.GhiChu,
                Sothe = t.Danhsachxetrongkho != null ? t.Danhsachxetrongkho.Sothe : null,
                BienSo = t.Danhsachxetrongkho != null ? t.Danhsachxetrongkho.BienSo : null,
                TenLaiXe = t.Danhsachxetrongkho != null ? t.Danhsachxetrongkho.TenLaiXe : null
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:guid}/file")]
    public async Task<IActionResult> GetFile(Guid id, [FromQuery] bool download = false)
    {
        var item = await _context.TaiLieuDinhKems.FindAsync(id);
        if (item == null)
        {
            return NotFound(new { message = "Không tìm thấy tài liệu đính kèm." });
        }

        var contentType = string.IsNullOrWhiteSpace(item.ContentType)
            ? "application/octet-stream"
            : item.ContentType;

        if (download)
        {
            return File(item.DuLieuFile, contentType, item.TenFile);
        }

        Response.Headers.ContentDisposition = $"inline; filename=\"{Uri.EscapeDataString(item.TenFile)}\"";
        return File(item.DuLieuFile, contentType);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var item = await _context.TaiLieuDinhKems.FindAsync(id);
        if (item == null)
        {
            return NotFound(new { message = "Không tìm thấy tài liệu đính kèm." });
        }

        _context.TaiLieuDinhKems.Remove(item);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã xóa tài liệu đính kèm." });
    }
}
