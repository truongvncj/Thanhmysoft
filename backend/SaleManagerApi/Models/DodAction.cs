using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagerApi.Models;

[Table("dod_actions")]
public class DodAction
{
    [Key]
    public int Id { get; set; }

    public int? TonKhoHienTaiId { get; set; }

    public int KhohangId { get; set; }

    [MaxLength(255)]
    public string? ViTri { get; set; }

    [Required]
    [MaxLength(100)]
    public string MaHang { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? TenSanPham { get; set; }

    public DateTime? NgaySanXuat { get; set; }

    public DateTime? HanSuDung { get; set; }

    public int SoLuongTon { get; set; }

    public int? SoPalletChan { get; set; }

    public int? SoThungLe { get; set; }

    /// <summary>
    /// NORMAL | FOCUS | CLEARANCE | DISPOSAL | WRITE_OFF
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string DodLevel { get; set; } = "NORMAL";

    [MaxLength(255)]
    public string? TrangThaiDOD { get; set; }

    /// <summary>
    /// Đã đánh dấu / dán nhãn DOD hay chưa
    /// </summary>
    public bool IsMarked { get; set; }

    /// <summary>
    /// Loại nhãn DOD đã dán (Clearance, Disposal, Write Off, Focus, Normal)
    /// </summary>
    [MaxLength(100)]
    public string? NhanDod { get; set; }

    public DateTime? MarkedAt { get; set; }

    [MaxLength(200)]
    public string? MarkedBy { get; set; }

    /// <summary>
    /// Danh sách các bước hành động đã hoàn thành theo quy chuẩn Action with DOD (JSON array of strings)
    /// </summary>
    [MaxLength(4000)]
    public string? ChecklistJson { get; set; }

    /// <summary>
    /// Nhóm đề xuất xử lý (VD: Xuất kênh GT, Báo cáo S&OE, Chương trình Clear hàng, QA kiểm tra, Đề xuất hủy...)
    /// </summary>
    [MaxLength(255)]
    public string? LoaiDeXuat { get; set; }

    /// <summary>
    /// Nội dung chi tiết đề xuất
    /// </summary>
    [MaxLength(2000)]
    public string? NoiDungDeXuat { get; set; }

    /// <summary>
    /// Chờ xử lý | Đã đánh dấu | Đã đề xuất | Đã duyệt | Hoàn tất
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string TrangThaiXuLy { get; set; } = "Chờ xử lý";

    [MaxLength(200)]
    public string? NguoiThucHien { get; set; }

    [MaxLength(200)]
    public string? NguoiDuyet { get; set; }

    public DateTime? NgayDuyet { get; set; }

    [MaxLength(1000)]
    public string? GhiChu { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
