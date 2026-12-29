using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Models;

namespace SaleManagerApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private const string AllFullPermissions =
        "Admin,Dashboard,ThuKho,SupKho,DataKho,LaiXeNang,LaiXe,BaoVe,Admin_NhaVanTai,Admin_LaiXe,Admin_NhanVien,Admin_PhanQuyen,Admin_KhoHang,Admin_BieuMau";

    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    private static bool IsAdminNhanvien(Nhanvien nv)
    {
        if (nv.Mnv.Equals("tr", StringComparison.OrdinalIgnoreCase)) return true;
        if ((nv.Chucdanh ?? string.Empty).Trim().Equals("Admin", StringComparison.OrdinalIgnoreCase)) return true;
        var perms = (nv.Permissions ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim());
        return perms.Any(p => p.Equals("Admin", StringComparison.OrdinalIgnoreCase));
    }

    private async Task<(string Username, string DisplayName, int Right)?> FindAdminAccountAsync(string username, string password)
    {
        var normalized = (username ?? string.Empty).Trim().ToLower();
        if (string.IsNullOrEmpty(normalized)) return null;

        var admin = await _context.Admins
            .FirstOrDefaultAsync(a => a.Name.ToLower() == normalized && a.Password == password);
        if (admin != null)
        {
            return (admin.Name, $"Admin ({admin.Name})", admin.Right);
        }

        var nv = await _context.Nhanviens
            .FirstOrDefaultAsync(n => n.Mnv.ToLower() == normalized && n.Password == password);
        if (nv != null && IsAdminNhanvien(nv))
        {
            return (nv.Mnv, string.IsNullOrWhiteSpace(nv.Tnv) ? nv.Mnv : nv.Tnv, 1);
        }

        return null;
    }

    public class AdminLoginDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [HttpPost("admin-login")]
    public async Task<IActionResult> AdminLogin([FromBody] AdminLoginDto dto)
    {
        var admin = await FindAdminAccountAsync(dto.Username, dto.Password);
        if (admin == null)
        {
            return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không đúng." });
        }

        return Ok(new
        {
            message = "Đăng nhập thành công",
            admin = new { name = admin.Value.Username, displayName = admin.Value.DisplayName, right = admin.Value.Right }
        });
    }

    public class CarrierLoginDto
    {
        public string MaNvt { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [HttpPost("carrier-login")]
    public async Task<IActionResult> CarrierLogin([FromBody] CarrierLoginDto dto)
    {
        var nvt = await _context.NhaVanTais
            .FirstOrDefaultAsync(n => n.MaNvt.ToLower() == dto.MaNvt.ToLower() && n.Password == dto.Password);

        if (nvt != null)
        {
            return Ok(new { message = "Đăng nhập thành công", carrier = new { nvt.MaNvt, nvt.TenNvt, isAdmin = false } });
        }

        // Cho phép user Admin đăng nhập vào phần hành Nhà Vận Tải với full quyền
        var admin = await FindAdminAccountAsync(dto.MaNvt, dto.Password);
        if (admin != null)
        {
            var firstNvt = await _context.NhaVanTais.OrderBy(n => n.MaNvt).FirstOrDefaultAsync();
            return Ok(new
            {
                message = "Đăng nhập thành công (Admin toàn quyền)",
                carrier = new
                {
                    maNvt = firstNvt?.MaNvt ?? admin.Value.Username,
                    tenNvt = firstNvt != null ? $"{firstNvt.TenNvt} (Admin)" : $"{admin.Value.DisplayName}",
                    isAdmin = true
                }
            });
        }

        return Unauthorized(new { message = "Mã nhà vận tải hoặc mật khẩu không đúng." });
    }

    public class DriverLoginDto
    {
        public string Sothe { get; set; } = string.Empty;
    }

    [HttpPost("driver-login")]
    public async Task<IActionResult> DriverLogin([FromBody] DriverLoginDto dto)
    {
        var input = (dto.Sothe ?? string.Empty).Trim();
        var inputLower = input.ToLower();

        var driver = await _context.Thenhathaus
            .FirstOrDefaultAsync(t => t.Sothe.Trim().ToLower() == inputLower);

        if (driver == null)
        {
            // Cho phép user Admin đăng nhập vào phần hành Lái xe bằng username Admin
            var adminRecord = await _context.Admins.FirstOrDefaultAsync(a => a.Name.ToLower() == inputLower);
            if (adminRecord != null)
            {
                return Ok(new
                {
                    message = "Đăng nhập thành công (Admin toàn quyền)",
                    driver = new
                    {
                        maLx = $"ADMIN_{adminRecord.Name}",
                        ten = $"Admin ({adminRecord.Name})",
                        sothe = adminRecord.Name,
                        tenNvt = "Admin",
                        isAdmin = true
                    }
                });
            }

            var adminNv = await _context.Nhanviens.FirstOrDefaultAsync(n => n.Mnv.ToLower() == inputLower);
            if (adminNv != null && IsAdminNhanvien(adminNv))
            {
                return Ok(new
                {
                    message = "Đăng nhập thành công (Admin toàn quyền)",
                    driver = new
                    {
                        maLx = $"ADMIN_{adminNv.Mnv}",
                        ten = string.IsNullOrWhiteSpace(adminNv.Tnv) ? adminNv.Mnv : adminNv.Tnv,
                        sothe = adminNv.Mnv,
                        tenNvt = "Admin",
                        isAdmin = true
                    }
                });
            }

            return Unauthorized(new { message = "Username không tồn tại." });
        }

        if (driver.TrangThai != 1)
        {
            return Unauthorized(new { message = "Thẻ nhà thầu chưa được duyệt hoặc đã bị khóa." });
        }

        var nvt = await _context.NhaVanTais.FirstOrDefaultAsync(n => n.MaNvt == driver.MaNvt);
        if (nvt != null && nvt.IsLocked)
        {
            return Unauthorized(new { message = "Nhà vận tải của bạn đang bị khóa, không thể đăng nhập và đăng ký vào kho." });
        }

        if (driver.Thoihanthe.Date < DateTime.UtcNow.AddHours(7).Date)
        {
            return Unauthorized(new { message = "Thẻ đã hết hạn. Vui lòng liên hệ nhà vận tải để gia hạn." });
        }

        return Ok(new { message = "Đăng nhập thành công", driver = new { driver.MaLx, driver.Ten, driver.Sothe, driver.TenNvt, isAdmin = false } });
    }

    public class NhanvienLoginDto
    {
        public string Mnv { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int? KhohangId { get; set; }
    }

    [HttpPost("nhanvien-login")]
    public async Task<IActionResult> NhanvienLogin([FromBody] NhanvienLoginDto dto)
    {
        var khohangName = "";
        if (dto.KhohangId.HasValue)
        {
            var kho = await _context.Khohangs.FindAsync(dto.KhohangId.Value);
            if (kho != null)
            {
                khohangName = kho.TenKho;
            }
        }

        var nhanvien = await _context.Nhanviens
            .FirstOrDefaultAsync(n => n.Mnv.ToLower() == dto.Mnv.ToLower() && n.Password == dto.Password);

        if (nhanvien != null)
        {
            var isAdmin = IsAdminNhanvien(nhanvien);
            var effectivePermissions = isAdmin ? AllFullPermissions : nhanvien.Permissions;

            return Ok(new
            {
                message = "Đăng nhập thành công",
                nhanvien = new
                {
                    nhanvien.Mnv,
                    nhanvien.Tnv,
                    nhanvien.Chucdanh,
                    nhanvien.Vitri,
                    permissions = effectivePermissions,
                    isAdmin
                },
                khohang = new { id = dto.KhohangId, name = khohangName }
            });
        }

        // Cho phép user trong bảng Admins đăng nhập vào phần hành Nhân viên với full quyền
        var admin = await _context.Admins
            .FirstOrDefaultAsync(a => a.Name.ToLower() == dto.Mnv.ToLower() && a.Password == dto.Password);
        if (admin != null)
        {
            return Ok(new
            {
                message = "Đăng nhập thành công (Admin toàn quyền)",
                nhanvien = new
                {
                    mnv = admin.Name,
                    tnv = $"Admin ({admin.Name})",
                    chucdanh = "Admin",
                    vitri = "Quản trị",
                    permissions = AllFullPermissions,
                    isAdmin = true
                },
                khohang = new { id = dto.KhohangId, name = khohangName }
            });
        }

        return Unauthorized(new { message = "Mã nhân viên hoặc mật khẩu không đúng." });
    }
}
