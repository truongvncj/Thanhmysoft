using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleManagerApi.Models;

[Table("dod_status_configs")]
public class DodStatusConfig
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// NORMAL | FOCUS | CLEARANCE | DISPOSAL | WRITE_OFF hoặc mã tùy chỉnh
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string LevelCode { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    [Required]
    [MaxLength(255)]
    public string Label { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ShortLabel { get; set; }

    [Required]
    [MaxLength(20)]
    public string BgColor { get; set; } = "#00B050";

    [Required]
    [MaxLength(20)]
    public string TextColor { get; set; } = "#FFFFFF";

    [MaxLength(1000)]
    public string? DefinitionVi { get; set; }

    [MaxLength(1000)]
    public string? DefinitionEn { get; set; }

    /// <summary>
    /// JSON array of Vietnamese action strings
    /// </summary>
    [MaxLength(4000)]
    public string? ActionsViJson { get; set; }

    /// <summary>
    /// JSON array of proposal preset options
    /// </summary>
    [MaxLength(2000)]
    public string? ProposalOptionsJson { get; set; }

    [MaxLength(100)]
    public string? DefaultLabelText { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
