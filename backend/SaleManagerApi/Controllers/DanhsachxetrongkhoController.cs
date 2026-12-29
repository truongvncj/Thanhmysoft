using System.IO.Compression;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Models;

namespace SaleManagerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DanhsachxetrongkhoController : ControllerBase
{
    private readonly AppDbContext _context;

    public DanhsachxetrongkhoController(AppDbContext context)
    {
        _context = context;
    }

    private static bool IsVoLoai(string? loaiNhapXuat)
    {
        return !string.IsNullOrWhiteSpace(loaiNhapXuat)
            && loaiNhapXuat.Contains("vỏ", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsTraVeLoai(string? loaiNhapXuat)
    {
        if (string.IsNullOrWhiteSpace(loaiNhapXuat)) return false;
        return loaiNhapXuat.Contains("trả về", StringComparison.OrdinalIgnoreCase)
            || loaiNhapXuat.Contains("đổi 1-1", StringComparison.OrdinalIgnoreCase)
            || loaiNhapXuat.Contains("xuất nhầm", StringComparison.OrdinalIgnoreCase)
            || loaiNhapXuat.Contains("hàng lỗi", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsNhapHangLoai(string? loaiNhapXuat)
    {
        return !IsVoLoai(loaiNhapXuat) && !IsTraVeLoai(loaiNhapXuat);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard([FromQuery] int? khohangId)
    {
        var today = DateTime.UtcNow.AddHours(7).Date;
        var tomorrow = today.AddDays(1);
        var sevenDaysAgo = today.AddDays(-7);
        var query = _context.Danhsachxetrongkhos
            .Where(d => (d.GioDangKy >= today && d.GioDangKy < tomorrow) 
                     || d.TrangThai < 3 
                     || (d.XacNhanRaCong_Time != null && d.XacNhanRaCong_Time >= sevenDaysAgo && d.XacNhanRaCong_Time < tomorrow));

        if (khohangId.HasValue)
        {
            query = query.Where(d => d.KhohangId == khohangId.Value);
        }

        var list = await query.ToListAsync();

        var earliestDate = list.Any() ? list.Min(d => d.GioDangKy) : sevenDaysAgo;
        if (earliestDate > sevenDaysAgo) earliestDate = sevenDaysAgo;

        var sothesCheckedToday = await _context.Danhsachxetrongkhos
            .Where(x => x.BaoVeKiemTra_PreTrip_Time != null && x.BaoVeKiemTra_PreTrip_Time.Value.Date == today)
            .Select(x => x.Sothe)
            .Distinct()
            .ToListAsync();

        var allChungTusToday = await _context.ChungTuVaoKhos
            .Where(c => c.NgayDangKy >= earliestDate && c.NgayDangKy < tomorrow)
            .ToListAsync();

        var allDanhsachToday = await _context.Danhsachxetrongkhos
            .Where(d => d.GioDangKy >= earliestDate && d.GioDangKy < tomorrow)
            .ToListAsync();

        var phatSinhQuery = _context.PhatSinhSanPhams
            .Where(p => p.ThoiGian >= earliestDate && p.ThoiGian < tomorrow);
        if (khohangId.HasValue)
        {
            phatSinhQuery = phatSinhQuery.Where(p => p.KhohangId == khohangId.Value);
        }
        var allPhatSinhs = await phatSinhQuery.ToListAsync();

        var xeIds = list.Select(d => d.Id).ToList();
        var allPickerTickets = await _context.PickerTickets
            .AsNoTracking()
            .Include(p => p.Participants)
            .Where(p => xeIds.Contains(p.DanhsachxetrongkhoId))
            .ToListAsync();

        var allTaiLieuDinhKems = await _context.TaiLieuDinhKems
            .Where(t => xeIds.Contains(t.DanhsachxetrongkhoId))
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

        var result = new List<object>();
        foreach (var dt in list)
        {
            var nextDt = allDanhsachToday.Where(d => d.Sothe == dt.Sothe && d.GioDangKy > dt.GioDangKy)
                             .OrderBy(d => d.GioDangKy)
                             .FirstOrDefault();

            var chungTus = allChungTusToday
                .Where(c => c.Sothe == dt.Sothe && 
                            c.NgayDangKy >= dt.GioDangKy && 
                            (nextDt == null || c.NgayDangKy < nextDt.GioDangKy))
                .ToList();

            var phatSinhs = allPhatSinhs
                .Where(p => p.Sothe == dt.Sothe &&
                            p.ThoiGian >= dt.GioDangKy &&
                            (nextDt == null || p.ThoiGian < nextDt.GioDangKy))
                .ToList();

            var hasPhieuXuatHang = phatSinhs.Any(p => p.LoaiPhatSinh == "Xuất");
            var hasPhieuNhapHang = phatSinhs.Any(p => p.LoaiPhatSinh == "Nhập" && IsNhapHangLoai(p.LoaiNhapXuat));
            var hasPhieuVo = phatSinhs.Any(p => IsVoLoai(p.LoaiNhapXuat));
            var hasPhieuTraVe = phatSinhs.Any(p => IsTraVeLoai(p.LoaiNhapXuat));

            var xePickerTickets = allPickerTickets.Where(p => p.DanhsachxetrongkhoId == dt.Id).ToList();
            object? BuildPickerStatusInfo(bool hasPhieu, string ticketType)
            {
                if (!hasPhieu) return null;
                var pt = xePickerTickets.FirstOrDefault(p => string.Equals(p.TicketType, ticketType, StringComparison.OrdinalIgnoreCase));
                if (pt == null)
                {
                    return new
                    {
                        status = "Waiting",
                        label = "Chờ xe nâng nhận",
                        pickers = Array.Empty<string>(),
                        completedAt = (DateTime?)null
                    };
                }

                var pickerNames = pt.Participants
                    .OrderByDescending(x => x.IsPrimary)
                    .ThenBy(x => x.JoinedAt)
                    .Select(x => string.IsNullOrWhiteSpace(x.PickerName) ? x.PickerMnv : x.PickerName)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Distinct()
                    .ToList();
                if (pickerNames.Count == 0 && (!string.IsNullOrWhiteSpace(pt.PickerName) || !string.IsNullOrWhiteSpace(pt.PickerMnv)))
                {
                    pickerNames.Add(string.IsNullOrWhiteSpace(pt.PickerName) ? pt.PickerMnv : pt.PickerName);
                }

                var isDone = string.Equals(pt.Status, "Completed", StringComparison.OrdinalIgnoreCase);
                return new
                {
                    status = isDone ? "Completed" : "InProgress",
                    label = isDone ? "Hoàn thành" : "Đang thực hiện",
                    pickers = pickerNames,
                    completedAt = pt.CompletedAt
                };
            }

            var pickerStatuses = new
            {
                xuat = BuildPickerStatusInfo(hasPhieuXuatHang, "xuat"),
                nhap = BuildPickerStatusInfo(hasPhieuNhapHang, "nhap"),
                vo = BuildPickerStatusInfo(hasPhieuVo, "vo"),
                trave = BuildPickerStatusInfo(hasPhieuTraVe, "trave")
            };

            List<string> ExtractChuY(IEnumerable<PhatSinhSanPham> list) => list
                .Select(p => (p.GhiChu ?? string.Empty).Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .Distinct()
                .ToList();

            var chuYByTicketType = new
            {
                xuat = ExtractChuY(phatSinhs.Where(p => p.LoaiPhatSinh == "Xuất")),
                nhap = ExtractChuY(phatSinhs.Where(p => p.LoaiPhatSinh == "Nhập" && IsNhapHangLoai(p.LoaiNhapXuat))),
                vo = ExtractChuY(phatSinhs.Where(p => IsVoLoai(p.LoaiNhapXuat))),
                trave = ExtractChuY(phatSinhs.Where(p => IsTraVeLoai(p.LoaiNhapXuat)))
            };

            var chungTuList = chungTus.Select(c => 
            {
                bool isStoDoc = c.LyDo == "Nhập hàng" || c.LyDo == "Nhập trung chuyển" || c.LyDo == "Xuất trung chuyển"
                    || !string.IsNullOrWhiteSpace(c.SoTransferOut) || !string.IsNullOrWhiteSpace(c.SoSTO);
                var docStr = isStoDoc ? (
                    !string.IsNullOrWhiteSpace(c.SoTransferOut) && !string.IsNullOrWhiteSpace(c.SoSTO) ? $"{c.SoTransferOut} - {c.SoSTO}" :
                    !string.IsNullOrWhiteSpace(c.SoTransferOut) ? c.SoTransferOut : c.SoSTO
                ) : c.SoShipment;
                
                if (string.IsNullOrWhiteSpace(docStr)) return null;
                return $"{c.LyDo}: {docStr}";
            }).Where(s => s != null).ToList();

            var stos = chungTus.Where(c => c.LyDo == "Nhập hàng" || c.LyDo == "Nhập trung chuyển" || c.LyDo == "Xuất trung chuyển"
                    || !string.IsNullOrWhiteSpace(c.SoTransferOut) || !string.IsNullOrWhiteSpace(c.SoSTO))
                .Select(c => 
                    !string.IsNullOrWhiteSpace(c.SoTransferOut) && !string.IsNullOrWhiteSpace(c.SoSTO) ? $"{c.SoTransferOut} - {c.SoSTO}" :
                    !string.IsNullOrWhiteSpace(c.SoTransferOut) ? c.SoTransferOut : c.SoSTO)
                .Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

            var shipments = chungTus.Select(c => c.SoShipment).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

            var traVeDetails = chungTus.Where(c => c.LyDo == "Nhập hàng trả về").Select(c => new
            {
                SoShipment = c.SoShipment,
                LyDoTraVe = c.LyDoTraVe,
                MaKhachHang = c.MaKhachHang
            }).ToList();

            var baoVeDaKiemTraPreTripHomNay = sothesCheckedToday.Contains(dt.Sothe);

            result.Add(new
            {
                dt.Id,
                dt.Sothe,
                dt.BienSo,
                dt.TenLaiXe,
                dt.TenNhaThauVanTai,
                dt.LyDoVaoKho,
                dt.TrangThai,
                dt.GioDangKy,
                dt.Pre_Tripchecklist_Time,
                dt.KiemTraVeSinh_Time,
                dt.XacNhanVaoCong_Time,
                dt.ThuKhoXacNhan_Time,
                dt.XuatKho_Time,
                dt.XacNhanRaCong_Time,
                dt.BaoVeKiemTra_Time,
                dt.BaoVeKiemTra_PreTrip_Time,
                dt.BaoVeKiemTraTrongKho_Time,
                dt.NhapKho_Time,
                dt.LyDoHuy,
                BaoVeDaKiemTraPreTripHomNay = baoVeDaKiemTraPreTripHomNay,
                ChungTus = chungTuList,
                STOs = stos,
                Shipments = shipments,
                TraVeDetails = traVeDetails,
                HasPhieuXuatHang = hasPhieuXuatHang,
                HasPhieuNhapHang = hasPhieuNhapHang,
                HasPhieuVo = hasPhieuVo,
                HasPhieuTraVe = hasPhieuTraVe,
                PickerStatuses = pickerStatuses,
                ChuYByTicketType = chuYByTicketType,
                TaiLieuDinhKems = allTaiLieuDinhKems.Where(t => t.DanhsachxetrongkhoId == dt.Id).ToList(),
                ThoiGianTrongSan = GetThoiGianTrongSan(dt)
            });
        }

        return Ok(result);
    }

    [HttpGet("scan-chungtu")]
    public async Task<IActionResult> GetScanChungTu(
        [FromQuery] int? khohangId,
        [FromQuery] bool onlyInYard = false,
        [FromQuery] string? trangThai = "all",
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] string? bienSo = null,
        [FromQuery] string? soShipment = null,
        [FromQuery] string? soSTO = null,
        [FromQuery] string? trangThaiChungTu = "all")
    {
        var query = _context.Danhsachxetrongkhos.AsQueryable();

        if (khohangId.HasValue)
        {
            query = query.Where(d => d.KhohangId == khohangId.Value);
        }

        if (onlyInYard)
        {
            // Tất cả các xe hiện đang trong sân (đã vào cổng, chưa ra cổng)
            query = query.Where(d => d.TrangThai == 1 || d.TrangThai == 2);
        }
        else
        {
            var statusKey = (trangThai ?? "all").Trim().ToLowerInvariant();
            if (statusKey == "trongsan")
            {
                query = query.Where(d => d.TrangThai == 1 || d.TrangThai == 2);
            }
            else if (statusKey == "hoanthanh")
            {
                query = query.Where(d => d.TrangThai == 3);
            }

            if (fromDate.HasValue)
            {
                var start = fromDate.Value.Date;
                query = query.Where(d => d.GioDangKy >= start);
            }
            if (toDate.HasValue)
            {
                var endExclusive = toDate.Value.Date.AddDays(1);
                query = query.Where(d => d.GioDangKy < endExclusive);
            }
        }

        if (!string.IsNullOrWhiteSpace(bienSo))
        {
            var term = bienSo.Trim();
            query = query.Where(d => EF.Functions.ILike(d.BienSo, $"%{term}%"));
        }

        var list = await query
            .OrderByDescending(d => d.GioDangKy)
            .Take(500)
            .ToListAsync();

        if (list.Count == 0)
        {
            return Ok(Array.Empty<object>());
        }

        var minDate = list.Min(d => d.GioDangKy).AddMinutes(-5);
        var maxDate = list.Max(d => d.GioDangKy).AddDays(2);
        var sothes = list.Select(d => d.Sothe).Distinct().ToList();
        var xeIds = list.Select(d => d.Id).ToList();

        var allChungTus = await _context.ChungTuVaoKhos
            .Where(c => sothes.Contains(c.Sothe) && c.NgayDangKy >= minDate && c.NgayDangKy <= maxDate)
            .ToListAsync();

        var allDanhsachForSothes = await _context.Danhsachxetrongkhos
            .Where(d => sothes.Contains(d.Sothe) && d.GioDangKy >= minDate && d.GioDangKy <= maxDate)
            .ToListAsync();

        var allAttachments = await _context.TaiLieuDinhKems
            .Where(t => xeIds.Contains(t.DanhsachxetrongkhoId))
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

        var shipmentFilters = (soShipment ?? string.Empty)
            .Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var stoFilters = (soSTO ?? string.Empty)
            .Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var docStatusFilter = (trangThaiChungTu ?? "all").Trim().ToLowerInvariant();

        var result = new List<object>();

        foreach (var dt in list)
        {
            var nextDt = allDanhsachForSothes
                .Where(d => d.Sothe == dt.Sothe && d.GioDangKy > dt.GioDangKy)
                .OrderBy(d => d.GioDangKy)
                .FirstOrDefault();

            var chungTus = allChungTus
                .Where(c => c.Sothe == dt.Sothe &&
                            c.NgayDangKy >= dt.GioDangKy.AddSeconds(-5) &&
                            (nextDt == null || c.NgayDangKy < nextDt.GioDangKy))
                .ToList();

            var stos = chungTus
                .Where(c => c.LyDo == "Nhập hàng" || c.LyDo == "Nhập trung chuyển" || c.LyDo == "Xuất trung chuyển"
                    || !string.IsNullOrWhiteSpace(c.SoTransferOut) || !string.IsNullOrWhiteSpace(c.SoSTO))
                .Select(c =>
                    !string.IsNullOrWhiteSpace(c.SoTransferOut) && !string.IsNullOrWhiteSpace(c.SoSTO) ? $"{c.SoTransferOut} - {c.SoSTO}" :
                    !string.IsNullOrWhiteSpace(c.SoTransferOut) ? c.SoTransferOut : c.SoSTO)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s!)
                .Distinct()
                .ToList();

            var shipments = chungTus
                .Select(c => c.SoShipment)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s!)
                .Distinct()
                .ToList();

            var chungTuList = chungTus.Select(c =>
            {
                bool isStoDoc = c.LyDo == "Nhập hàng" || c.LyDo == "Nhập trung chuyển" || c.LyDo == "Xuất trung chuyển"
                    || !string.IsNullOrWhiteSpace(c.SoTransferOut) || !string.IsNullOrWhiteSpace(c.SoSTO);
                var docStr = isStoDoc ? (
                    !string.IsNullOrWhiteSpace(c.SoTransferOut) && !string.IsNullOrWhiteSpace(c.SoSTO) ? $"{c.SoTransferOut} - {c.SoSTO}" :
                    !string.IsNullOrWhiteSpace(c.SoTransferOut) ? c.SoTransferOut : c.SoSTO
                ) : c.SoShipment;

                if (string.IsNullOrWhiteSpace(docStr)) return null;
                return $"{c.LyDo}: {docStr}";
            }).Where(s => s != null).ToList();

            var attachments = allAttachments.Where(t => t.DanhsachxetrongkhoId == dt.Id).ToList();

            if (shipmentFilters.Count > 0)
            {
                bool matchShipment = shipmentFilters.Any(term =>
                    shipments.Any(s => s.Contains(term, StringComparison.OrdinalIgnoreCase))
                    || attachments.Any(a => !string.IsNullOrWhiteSpace(a.SoChungTu) && a.SoChungTu.Contains(term, StringComparison.OrdinalIgnoreCase)));
                if (!matchShipment) continue;
            }

            if (stoFilters.Count > 0)
            {
                bool matchSto = stoFilters.Any(term =>
                    stos.Any(s => s.Contains(term, StringComparison.OrdinalIgnoreCase))
                    || chungTus.Any(c => (!string.IsNullOrWhiteSpace(c.SoSTO) && c.SoSTO.Contains(term, StringComparison.OrdinalIgnoreCase))
                                      || (!string.IsNullOrWhiteSpace(c.SoTransferOut) && c.SoTransferOut.Contains(term, StringComparison.OrdinalIgnoreCase)))
                    || attachments.Any(a => !string.IsNullOrWhiteSpace(a.SoChungTu) && a.SoChungTu.Contains(term, StringComparison.OrdinalIgnoreCase)));
                if (!matchSto) continue;
            }

            if (docStatusFilter == "da_dinh_kem" && attachments.Count == 0) continue;
            if (docStatusFilter == "chua_dinh_kem" && attachments.Count > 0) continue;

            var nhanVienCount = attachments.Count(a => a.LoaiNguoiDinhKem == "NhanVien");
            var laiXeCount = attachments.Count(a => a.LoaiNguoiDinhKem != "NhanVien");

            result.Add(new
            {
                dt.Id,
                dt.Sothe,
                dt.BienSo,
                dt.TenLaiXe,
                dt.TenNhaThauVanTai,
                dt.LyDoVaoKho,
                dt.TrangThai,
                dt.GioDangKy,
                dt.XacNhanVaoCong_Time,
                dt.XacNhanRaCong_Time,
                dt.KhohangId,
                ChungTus = chungTuList,
                STOs = stos,
                Shipments = shipments,
                TaiLieuDinhKems = attachments,
                SoFileNhanVien = nhanVienCount,
                SoFileLaiXe = laiXeCount
            });
        }

        return Ok(result);
    }

    public class ScanZipEntryDto
    {
        public Guid Id { get; set; }
        public string EntryPath { get; set; } = string.Empty;
    }

    [HttpPost("download-scan-zip")]
    [RequestSizeLimit(104_857_600)]
    [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
    public async Task<IActionResult> DownloadScanZip(
        [FromForm] IFormFile? excelFile,
        [FromForm] string? entriesJson,
        [FromForm] string? zipFileName)
    {
        var entries = new List<ScanZipEntryDto>();
        if (!string.IsNullOrWhiteSpace(entriesJson))
        {
            entries = JsonSerializer.Deserialize<List<ScanZipEntryDto>>(
                entriesJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<ScanZipEntryDto>();
        }

        var attachmentIds = entries.Select(e => e.Id).Distinct().ToList();
        var attachmentsMap = attachmentIds.Count > 0
            ? await _context.TaiLieuDinhKems
                .Where(t => attachmentIds.Contains(t.Id))
                .ToDictionaryAsync(t => t.Id)
            : new Dictionary<Guid, TaiLieuDinhKem>();

        var ms = new MemoryStream();
        using (var archive = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
        {
            if (excelFile != null && excelFile.Length > 0)
            {
                var excelName = Path.GetFileName(excelFile.FileName);
                if (string.IsNullOrWhiteSpace(excelName)) excelName = "DanhSach_ScanChungTu.xlsx";
                var excelEntry = archive.CreateEntry(excelName, CompressionLevel.Fastest);
                using var entryStream = excelEntry.Open();
                await excelFile.CopyToAsync(entryStream);
            }

            var usedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in entries)
            {
                if (!attachmentsMap.TryGetValue(item.Id, out var att) || att.DuLieuFile == null || att.DuLieuFile.Length == 0)
                {
                    continue;
                }

                var normalizedPath = (item.EntryPath ?? string.Empty).Replace('\\', '/').TrimStart('/');
                if (string.IsNullOrWhiteSpace(normalizedPath) || normalizedPath.Contains(".."))
                {
                    normalizedPath = $"FileDinhKem/{Path.GetFileName(att.TenFile)}";
                }

                // Ensure unique entry path inside archive
                var finalPath = normalizedPath;
                int dupIdx = 2;
                while (!usedPaths.Add(finalPath))
                {
                    var dir = Path.GetDirectoryName(normalizedPath)?.Replace('\\', '/');
                    var nameNoExt = Path.GetFileNameWithoutExtension(normalizedPath);
                    var ext = Path.GetExtension(normalizedPath);
                    finalPath = string.IsNullOrEmpty(dir)
                        ? $"{nameNoExt}_{dupIdx}{ext}"
                        : $"{dir}/{nameNoExt}_{dupIdx}{ext}";
                    dupIdx++;
                }

                var fileEntry = archive.CreateEntry(finalPath, CompressionLevel.NoCompression);
                using var fileStream = fileEntry.Open();
                await fileStream.WriteAsync(att.DuLieuFile, 0, att.DuLieuFile.Length);
            }
        }

        ms.Position = 0;
        var outName = !string.IsNullOrWhiteSpace(zipFileName)
            ? Path.GetFileName(zipFileName)
            : $"ScanChungTu_{DateTime.UtcNow.AddHours(7):yyyyMMdd_HHmm}.zip";
        if (!outName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
        {
            outName += ".zip";
        }

        return File(ms, "application/zip", outName);
    }

    private string GetThoiGianTrongSan(Danhsachxetrongkho dt)
    {
        if (dt.XacNhanVaoCong_Time == null) return "00:00:00";
        
        var startTime = dt.XacNhanVaoCong_Time.Value;
        var endTime = dt.XacNhanRaCong_Time ?? DateTime.UtcNow.AddHours(7);
        var diff = endTime - startTime;
        
        return $"{(int)diff.TotalHours:00}:{diff.Minutes:00}:{diff.Seconds:00}";
    }

    [HttpPost("update-status/{id}")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] int newStatus)
    {
        var record = await _context.Danhsachxetrongkhos.FindAsync(id);
        if (record == null) return NotFound(new { message = "Không tìm thấy chuyến xe." });

        if (newStatus < 0 || newStatus > 3) return BadRequest(new { message = "Trạng thái không hợp lệ." });

        // Thủ kho chỉ được xác nhận hoàn thành (newStatus == 2) khi xe nâng đã hoàn thành cẩu toàn bộ các phiếu của xe này
        if (newStatus == 2)
        {
            var nextTrip = await _context.Danhsachxetrongkhos
                .AsNoTracking()
                .Where(d => d.Sothe == record.Sothe && d.GioDangKy > record.GioDangKy)
                .OrderBy(d => d.GioDangKy)
                .FirstOrDefaultAsync();

            var phatSinhsQuery = _context.PhatSinhSanPhams
                .AsNoTracking()
                .Where(p => p.Sothe == record.Sothe
                         && p.ThoiGian >= record.GioDangKy
                         && (nextTrip == null || p.ThoiGian < nextTrip.GioDangKy));
            if (record.KhohangId.HasValue)
            {
                phatSinhsQuery = phatSinhsQuery.Where(p => p.KhohangId == record.KhohangId.Value);
            }
            var tripPhatSinhs = await phatSinhsQuery.ToListAsync();

            var requiredTypes = new List<(string Code, string Label)>();
            if (tripPhatSinhs.Any(p => p.LoaiPhatSinh == "Xuất"))
                requiredTypes.Add(("xuat", "Phiếu cẩu hàng xuất"));
            if (tripPhatSinhs.Any(p => p.LoaiPhatSinh == "Nhập" && IsNhapHangLoai(p.LoaiNhapXuat)))
                requiredTypes.Add(("nhap", "Phiếu cẩu hàng nhập"));
            if (tripPhatSinhs.Any(p => IsVoLoai(p.LoaiNhapXuat)))
                requiredTypes.Add(("vo", "Phiếu cẩu vỏ"));
            if (tripPhatSinhs.Any(p => IsTraVeLoai(p.LoaiNhapXuat)))
                requiredTypes.Add(("trave", "Phiếu cẩu hàng trả về"));

            if (requiredTypes.Count > 0)
            {
                var pickerTickets = await _context.PickerTickets
                    .AsNoTracking()
                    .Where(p => p.DanhsachxetrongkhoId == record.Id)
                    .ToListAsync();

                var notCompleted = new List<string>();
                foreach (var reqType in requiredTypes)
                {
                    var pt = pickerTickets.FirstOrDefault(p => string.Equals(p.TicketType, reqType.Code, StringComparison.OrdinalIgnoreCase));
                    if (pt == null)
                    {
                        notCompleted.Add($"{reqType.Label} (Chờ xe nâng nhận)");
                    }
                    else if (!string.Equals(pt.Status, "Completed", StringComparison.OrdinalIgnoreCase))
                    {
                        notCompleted.Add($"{reqType.Label} (Đang thực hiện)");
                    }
                }

                if (notCompleted.Count > 0)
                {
                    return BadRequest(new
                    {
                        message = $"Chưa thể xác nhận hoàn thành! Xe nâng chưa hoàn thành cẩu: {string.Join(", ", notCompleted)}."
                    });
                }
            }
        }

        record.TrangThai = newStatus;
        
        // Cập nhật thời gian theo trạng thái
        var now = DateTime.UtcNow.AddHours(7);
        if (newStatus == 1) 
        {
            record.XacNhanVaoCong_Time = now;
        }
        else if (newStatus == 2)
        {
            record.ThuKhoXacNhan_Time = now;
        }
        else if (newStatus == 3)
        {
            record.XacNhanRaCong_Time = now;
        }

        _context.Entry(record).State = EntityState.Modified;
        
        // Optionally update the original DangTai table to keep them in sync if other parts of the system rely on it
        var today = DateTime.UtcNow.AddHours(7).Date;
        var dangTai = await _context.DangTais.FirstOrDefaultAsync(d => d.Sothe == record.Sothe && d.NgayDangTai.Date == today);
        if (dangTai != null)
        {
            dangTai.TrangThai = newStatus;
            _context.Entry(dangTai).State = EntityState.Modified;
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Cập nhật trạng thái thành công." });
    }

    public class RejectDangKyRequest
    {
        public string Reason { get; set; } = string.Empty;
    }

    [HttpPost("reject-dangky/{id}")]
    public async Task<IActionResult> RejectDangKy(Guid id, [FromBody] RejectDangKyRequest request)
    {
        var record = await _context.Danhsachxetrongkhos.FindAsync(id);
        if (record == null) return NotFound(new { message = "Không tìm thấy chuyến xe." });

        if (record.TrangThai != 0) return BadRequest(new { message = "Chuyến xe không ở trạng thái Đã đăng ký." });

        record.TrangThai = 3; // Hoàn thành (nhưng bị hủy)
        record.LyDoHuy = request.Reason;
        record.XacNhanRaCong_Time = DateTime.UtcNow.AddHours(7);

        _context.Entry(record).State = EntityState.Modified;
        
        var today = DateTime.UtcNow.AddHours(7).Date;
        var tomorrow = today.AddDays(1);
        var dangTai = await _context.DangTais.FirstOrDefaultAsync(d => d.Sothe == record.Sothe && d.NgayDangTai >= today && d.NgayDangTai < tomorrow && d.TrangThai == 0);
        if (dangTai != null)
        {
            dangTai.TrangThai = 3;
            dangTai.LyDoHuy = request.Reason;
            _context.Entry(dangTai).State = EntityState.Modified;
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Đã từ chối phiếu đăng ký thành công." });
    }

    [HttpPost("update-xuatkho/{id}")]
    public async Task<IActionResult> UpdateXuatKho(Guid id)
    {
        var record = await _context.Danhsachxetrongkhos.FindAsync(id);
        if (record == null) return NotFound(new { message = "Không tìm thấy chuyến xe." });

        if (record.TrangThai != 1) return BadRequest(new { message = "Chuyến xe không ở trạng thái Trong sân." });

        record.XuatKho_Time = DateTime.UtcNow.AddHours(7);
        _context.Entry(record).State = EntityState.Modified;
        
        await _context.SaveChangesAsync();

        return Ok(new { message = "Xác nhận xuất kho thành công." });
    }

    [HttpPost("update-nhapkho/{id}")]
    public async Task<IActionResult> UpdateNhapKho(Guid id)
    {
        var record = await _context.Danhsachxetrongkhos.FindAsync(id);
        if (record == null) return NotFound(new { message = "Không tìm thấy chuyến xe." });

        if (record.TrangThai != 1) return BadRequest(new { message = "Chuyến xe không ở trạng thái Trong sân." });

        record.NhapKho_Time = DateTime.UtcNow.AddHours(7);
        _context.Entry(record).State = EntityState.Modified;
        
        await _context.SaveChangesAsync();

        return Ok(new { message = "Xác nhận nhập kho thành công." });
    }

    [HttpPost("reject-nhapkho/{id}")]
    public async Task<IActionResult> RejectNhapKho(Guid id, [FromBody] RejectXuatKhoRequest request)
    {
        var record = await _context.Danhsachxetrongkhos.FindAsync(id);
        if (record == null) return NotFound(new { message = "Không tìm thấy chuyến xe." });

        if (record.TrangThai != 1) return BadRequest(new { message = "Chuyến xe không ở trạng thái Trong sân." });

        record.TrangThai = 2; // Cho ra cổng luôn
        record.NhapKho_Time = DateTime.UtcNow.AddHours(7);
        record.LyDoHuy = request.LyDoHuy;
        
        _context.Entry(record).State = EntityState.Modified;
        
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đã hủy yêu cầu nhập kho và chuyển trạng thái ra cổng." });
    }

    public class RejectXuatKhoRequest
    {
        public string LyDoHuy { get; set; } = string.Empty;
    }

    [HttpPost("reject-xuatkho/{id}")]
    public async Task<IActionResult> RejectXuatKho(Guid id, [FromBody] RejectXuatKhoRequest request)
    {
        var record = await _context.Danhsachxetrongkhos.FindAsync(id);
        if (record == null) return NotFound(new { message = "Không tìm thấy chuyến xe." });

        if (record.TrangThai != 1) return BadRequest(new { message = "Chuyến xe không ở trạng thái Trong sân." });

        record.TrangThai = 2;
        record.ThuKhoXacNhan_Time = DateTime.UtcNow.AddHours(7);
        record.LyDoHuy = request.LyDoHuy;
        _context.Entry(record).State = EntityState.Modified;
        
        var today = DateTime.UtcNow.AddHours(7).Date;
        var dangTai = await _context.DangTais.FirstOrDefaultAsync(d => d.Sothe == record.Sothe && d.NgayDangTai.Date == today);
        if (dangTai != null)
        {
            dangTai.TrangThai = 2;
            dangTai.LyDoHuy = request.LyDoHuy;
            _context.Entry(dangTai).State = EntityState.Modified;
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Hủy yêu cầu xuất kho thành công. Xe đã chuyển ra cổng." });
    }

    [HttpPost("update-changbuoc/{id}")]
    public async Task<IActionResult> UpdateChangBuoc(Guid id)
    {
        var record = await _context.Danhsachxetrongkhos.FindAsync(id);
        if (record == null) return NotFound(new { message = "Không tìm thấy chuyến xe." });

        if (record.TrangThai != 1) return BadRequest(new { message = "Chuyến xe không ở trạng thái Trong sân." });

        record.BaoVeKiemTraTrongKho_Time = DateTime.UtcNow.AddHours(7);
        _context.Entry(record).State = EntityState.Modified;
        
        await _context.SaveChangesAsync();

        return Ok(new { message = "Xác nhận chằng buộc thành công." });
    }

    public class VesinhAnswerDto
    {
        public int ParamId { get; set; }
        public bool KetQua { get; set; }
        public string? GhiChu { get; set; }
    }

    public class BaoVeKiemTraRequest
    {
        public string Sothe { get; set; } = string.Empty;
        public List<VesinhAnswerDto> Answers { get; set; } = new();
        public string? ChecklistData { get; set; }
    }

    [HttpPost("baove-kiemtra")]
    public async Task<IActionResult> BaoVeKiemTra([FromBody] BaoVeKiemTraRequest request)
    {
        var sothe = request.Sothe?.Trim();
        if (string.IsNullOrEmpty(sothe)) return BadRequest(new { message = "Số thẻ không hợp lệ" });

        var today = DateTime.UtcNow.AddHours(7).Date;
        var record = await _context.Danhsachxetrongkhos
            .FirstOrDefaultAsync(x => x.Sothe == sothe && x.GioDangKy.Date == today);

        if (record == null) return NotFound(new { message = "Không tìm thấy xe trong danh sách" });

        var driver = await _context.Thenhathaus.FirstOrDefaultAsync(t => t.Sothe.Trim() == sothe);
        
        // Save Pre-trip if provided
        if (!string.IsNullOrEmpty(request.ChecklistData))
        {
            var checklistRecord = new DailyPreTripChecklist
            {
                Id = Guid.NewGuid(),
                Date = DateTime.UtcNow.AddHours(7),
                MaLx = driver?.MaLx ?? "",
                TenLx = driver?.Ten ?? "",
                MaNvt = driver?.MaNvt ?? "",
                TenNvt = driver?.TenNvt ?? "",
                Sothe = sothe,
                ChecklistData = request.ChecklistData
            };
            _context.DailyPreTripChecklists.Add(checklistRecord);
            
            // Đánh dấu là đã kiểm tra PreTrip hôm nay
            record.BaoVeKiemTra_PreTrip_Time = DateTime.UtcNow.AddHours(7);
        }

        // Save Ve Sinh if provided
        if (request.Answers != null && request.Answers.Count > 0)
        {
            var activeParams = await _context.KiemtravesinhxeParams.Where(p => p.IsActive).ToListAsync();
            var details = new List<DailyKiemtravesinhxeDetail>();
            
            foreach(var param in activeParams)
            {
                var answer = request.Answers.FirstOrDefault(a => a.ParamId == param.Id);
                if (answer == null) return BadRequest(new { message = $"Thiếu câu trả lời cho mục: {param.NoiDung}" });
                if (answer.KetQua != param.DapAnDat) return BadRequest(new { message = "Không đạt tiêu chuẩn vệ sinh, vui lòng báo tài xế xử lý lại." });

                details.Add(new DailyKiemtravesinhxeDetail
                {
                    ParamId = param.Id,
                    KetQua = answer.KetQua,
                    GhiChu = answer.GhiChu
                });
            }

            var lanVaoKho = await _context.DailyKiemtravesinhxes
                .Where(d => d.Sothe == sothe && d.NgayKiemTra.Date == today).CountAsync() + 1;

            var hygieneCheck = new DailyKiemtravesinhxe
            {
                TenNhaThau = driver?.TenNvt ?? "",
                TenLaiXe = driver?.Ten ?? "",
                MaLx = driver?.MaLx ?? "",
                MaNvt = driver?.MaNvt ?? "",
                Sothe = sothe,
                NgayKiemTra = DateTime.UtcNow.AddHours(7),
                LanVaoKhoTrongNgay = lanVaoKho,
                Details = details
            };
            _context.DailyKiemtravesinhxes.Add(hygieneCheck);
        }

        record.BaoVeKiemTra_Time = DateTime.UtcNow.AddHours(7);
        _context.Entry(record).State = EntityState.Modified;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Lưu kết quả kiểm tra thành công" });
    }

    [HttpPost("update-trave-details")]
    public async Task<IActionResult> UpdateTraVeDetails([FromBody] UpdateTraVeDetailsRequest req)
    {
        var chungTus = await _context.ChungTuVaoKhos
            .Where(c => c.Sothe == req.Sothe && c.SoShipment == req.SoShipment && c.LyDo == "Nhập hàng trả về")
            .ToListAsync();

        if (chungTus.Count == 0) return NotFound(new { message = "Không tìm thấy chứng từ" });

        foreach (var c in chungTus)
        {
            c.LyDoTraVe = req.LyDoTraVe;
            c.MaKhachHang = req.MaKhachHang;
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã cập nhật" });
    }

    public class UpdateTraVeDetailsRequest
    {
        public string Sothe { get; set; }
        public string SoShipment { get; set; }
        public string LyDoTraVe { get; set; }
        public string MaKhachHang { get; set; }
    }
}
