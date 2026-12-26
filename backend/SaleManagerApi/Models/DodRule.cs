using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagerApi.Models;

[Table("dod_rules")]
public class DodRule
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// "SKU" (theo Mã sản phẩm cụ thể như Master Data) hoặc "GROUP" (theo nhóm sản phẩm / Pack Type / Pack Size như bảng DOD rule)
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string RuleScope { get; set; } = "SKU";

    [MaxLength(100)]
    public string? MaSanPham { get; set; }

    [Required]
    [MaxLength(500)]
    public string RuleName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? PackType { get; set; }

    [MaxLength(150)]
    public string? PackSize { get; set; }

    /// <summary>
    /// Vòng đời sản phẩm (Shelf-life, ngày)
    /// </summary>
    public int ShelfLifeDays { get; set; }

    /// <summary>
    /// Độ bền (Durability B, ngày) nếu khác Shelf-life
    /// </summary>
    public int? DurabilityDays { get; set; }

    /// <summary>
    /// Ngưỡng tuổi sản phẩm (ngày) cho mức Normal / Bình thường (Freshness Level 1): tuổi <= NormalDays
    /// </summary>
    public int NormalDays { get; set; }

    /// <summary>
    /// Ngưỡng tuổi sản phẩm (ngày) cho mức Focus / Sản phẩm chú trọng (Freshness Level 2): tuổi <= FocusDays
    /// </summary>
    public int FocusDays { get; set; }

    /// <summary>
    /// Ngưỡng New Focus (nếu cấu hình theo bảng DOD rule mới)
    /// </summary>
    public int? NewFocusDays { get; set; }

    /// <summary>
    /// Ngưỡng tuổi sản phẩm (ngày) cho mức Clearance / Giải phóng hàng tồn (Emergency Order): tuổi <= ClearanceDays
    /// </summary>
    public int ClearanceDays { get; set; }

    /// <summary>
    /// Ngưỡng tuổi sản phẩm (ngày) cho mức Disposal / Hủy hàng: tuổi <= DisposalDays (vượt quá là Write Off / Hết hạn hủy)
    /// </summary>
    public int DisposalDays { get; set; }

    [MaxLength(1000)]
    public string? Note { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
