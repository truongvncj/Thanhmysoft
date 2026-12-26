using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Models;

namespace SaleManagerApi.Services;

public class DodLevelDefinition
{
    public int Id { get; set; }
    public string Level { get; set; } = string.Empty;
    public int Priority { get; set; }
    public int DisplayOrder { get; set; }
    public string Label { get; set; } = string.Empty;
    public string ShortLabel { get; set; } = string.Empty;
    public string V101Label { get; set; } = string.Empty;
    public string BgColor { get; set; } = "#00B050";
    public string TextColor { get; set; } = "#FFFFFF";
    public string DefinitionVi { get; set; } = string.Empty;
    public string DefinitionEn { get; set; } = string.Empty;
    public List<string> ActionsVi { get; set; } = new();
    public List<string> ActionsEn { get; set; } = new();
    public List<string> ProposalOptions { get; set; } = new();
    public string DefaultLabelText { get; set; } = string.Empty;
}

public class DodCalculationResult
{
    public string DodLevel { get; set; } = "UNKNOWN";
    public string TrangThaiDOD { get; set; } = "CHƯA CÓ DATE";
    public string V101Status { get; set; } = string.Empty;
    public string BgColor { get; set; } = "#E2E8F0";
    public string TextColor { get; set; } = "#475569";
    public DateTime? NgaySanXuat { get; set; }
    public DateTime? HanSuDung { get; set; }
    public int? ShelfLifeDays { get; set; }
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
}

public class DodCalculationService
{
    private static readonly List<DodLevelDefinition> _definitions = new()
    {
        new DodLevelDefinition
        {
            Level = "NORMAL",
            Priority = 4,
            Label = "Normal / Bình thường",
            ShortLabel = "Normal",
            V101Label = "4. Freshness Level 1",
            BgColor = "#00B050",
            TextColor = "#FFFFFF",
            DefinitionVi = "Các sản phẩm có tuổi thuộc nhóm \"Normal\" trong danh mục phân loại DOD.",
            DefinitionEn = "Product with the age in the category \"Normal\" of DOD table.",
            ActionsVi = new()
            {
                "Không có yêu cầu cụ thể. Sản phẩm có thể được xuất bán cho khách hàng bất kỳ."
            },
            ActionsEn = new()
            {
                "No specific request. Product can be released to any customer."
            },
            ProposalOptions = new()
            {
                "Xuất bán bình thường theo FEFO"
            },
            DefaultLabelText = "Normal"
        },
        new DodLevelDefinition
        {
            Level = "FOCUS",
            Priority = 3,
            Label = "Focus / Sản phẩm Chú trọng",
            ShortLabel = "Focus",
            V101Label = "3. Freshness Level 2",
            BgColor = "#92D050",
            TextColor = "#000000",
            DefinitionVi = "Các sản phẩm có tuổi thuộc nhóm \"Sản phẩm chú trọng\" trong danh mục phân loại DOD.",
            DefinitionEn = "Product with the age in the category \"Focus\" of DOD table.",
            ActionsVi = new()
            {
                "Khách hàng chọn lọc: xuất bán cho General Trade hoặc các kênh/khách hàng KA không có yêu cầu chặt về tuổi sản phẩm.",
                "Nhấn mạnh trong cuộc họp S&OE: yêu cầu RCD hành động để bán sản phẩm trong vòng tối đa 2 tháng.",
                "Nêu vấn đề trong cuộc họp S&OP nếu không có hoặc ít bán ra sau 2 tháng để Giám đốc Bán hàng & Thương mại hành động.",
                "Kiểm soát rủi ro tiềm ẩn: tránh vi phạm nguyên tắc FEFO."
            },
            ActionsEn = new()
            {
                "Selective customer: release to General Trade or other channels/KA without tight product age requirements.",
                "S&OE meeting high-light: require RCD to take action to clear products within maximum of 2 months.",
                "High-light in S&OP meeting if no/less movement after 2 months for Sales & Commercial Director to take action.",
                "Potential risk: Break FEFO."
            },
            ProposalOptions = new()
            {
                "Ưu tiên xuất kênh GT / khách hàng chọn lọc",
                "Đưa vào báo cáo cuộc họp S&OE (clear trong 2 tháng)",
                "Báo cáo cuộc họp S&OP cho GĐ Bán hàng & Thương mại"
            },
            DefaultLabelText = "Focus"
        },
        new DodLevelDefinition
        {
            Level = "CLEARANCE",
            Priority = 2,
            Label = "Clearance / Giải phóng hàng tồn",
            ShortLabel = "Clearance",
            V101Label = "2. Emergency Order",
            BgColor = "#FFFF00",
            TextColor = "#000000",
            DefinitionVi = "Các sản phẩm có tuổi thuộc nhóm \"Giải phóng hàng tồn\" trong danh mục phân loại DOD.",
            DefinitionEn = "Product with the age in the category \"Clearance\" of DOD table.",
            ActionsVi = new()
            {
                "Trưởng kho thông tin đến các bên liên quan (SCM nhà máy, Trưởng phòng kế hoạch toàn quốc, Trưởng phòng ban liên quan).",
                "Giám đốc bán hàng, Giám đốc thương mại, Giám đốc tài chính đưa ra hoạt động khuyến mãi hoặc chương trình đặc biệt để giải phóng hàng tồn.",
                "Dán nhãn DOD \"Clearance\" bởi Trưởng kho."
            },
            ActionsEn = new()
            {
                "WH leader inform interested parties (SCM, National Planning Manager, other related managers).",
                "Sales, Commercial and Finance Director to give Promotion activity or special program to clear stock.",
                "DOD label \"Clearance\" sticked by WH leader."
            },
            ProposalOptions = new()
            {
                "Thông báo SCM & Trưởng phòng kế hoạch toàn quốc",
                "Đề xuất chương trình khuyến mãi / đặc biệt để giải phóng hàng tồn",
                "Đã dán nhãn DOD \"Clearance\" và khoanh vùng ưu tiên xuất gấp"
            },
            DefaultLabelText = "Clearance"
        },
        new DodLevelDefinition
        {
            Level = "DISPOSAL",
            Priority = 1,
            Label = "Disposal / Hủy hàng",
            ShortLabel = "Disposal",
            V101Label = "1. DISPOSAL",
            BgColor = "#FF0000",
            TextColor = "#FFFFFF",
            DefinitionVi = "Các sản phẩm có tuổi thuộc nhóm \"Hủy hàng\" trong danh mục phân loại DOD.",
            DefinitionEn = "Product with the age in the category \"Disposal\" of DOD table.",
            ActionsVi = new()
            {
                "Với sản phẩm PET: WH team yêu cầu QA kiểm tra chất lượng và xin phê duyệt của Plant Director để release sản phẩm cho chương trình clear hàng.",
                "Yêu cầu chương trình đặc biệt cho nhân viên bởi SC, Phòng Nhân sự (HR) và Tài chính (Finance).",
                "Hoặc lập Yêu cầu hủy hàng (Request Write off) bởi bộ phận kho.",
                "Dán nhãn DOD \"Disposal\" bởi Trưởng kho."
            },
            ActionsEn = new()
            {
                "With PET product, WH request QA to check quality and get approval of Plant Director to release product for clearance program.",
                "Request for a special program to staff action by SC, HR & Finance.",
                "Request Write off by Warehouse team.",
                "DOD label \"Disposal\" sticked by WH leader."
            },
            ProposalOptions = new()
            {
                "Yêu cầu QA kiểm tra chất lượng & xin duyệt Plant Director (PET)",
                "Đề xuất chương trình nội bộ cho nhân viên (SC/HR/Finance)",
                "Đề xuất hủy hàng (Request Write off)"
            },
            DefaultLabelText = "Disposal"
        },
        new DodLevelDefinition
        {
            Level = "WRITE_OFF",
            Priority = 0,
            Label = "Write Off / Hết hạn hủy",
            ShortLabel = "Write Off",
            V101Label = "0. WRITE OFF",
            BgColor = "#7F1D1D",
            TextColor = "#FFFFFF",
            DefinitionVi = "Sản phẩm đã vượt quá hạn sử dụng (Expired Day) / vượt ngưỡng Disposal, bắt buộc cách ly và lập biên bản hủy hàng.",
            DefinitionEn = "Product has passed Expired Day / Disposal threshold. Must quarantine and process Write Off.",
            ActionsVi = new()
            {
                "Cách ly ngay lập tức, khóa xuất hàng trên hệ thống và dán nhãn \"Write Off / Chờ hủy\".",
                "Bộ phận kho lập hồ sơ đề xuất hủy hàng (Request Write off) gửi QA, SC và Tài chính phê duyệt.",
                "Bàn giao khu vực hàng chờ hủy và theo dõi đến khi hoàn tất tiêu hủy."
            },
            ActionsEn = new()
            {
                "Quarantine immediately, block dispatch and stick \"Write Off\" label.",
                "Submit Request Write off dossier to QA, SC and Finance for approval.",
                "Transfer to disposal area and track until physical destruction is complete."
            },
            ProposalOptions = new()
            {
                "Cách ly & lập biên bản hủy hàng (Request Write off)",
                "Chuyển khu vực hàng chờ hủy"
            },
            DefaultLabelText = "Write Off"
        }
    };

    private static readonly Dictionary<string, DodLevelDefinition> _defByLevel =
        _definitions.ToDictionary(d => d.Level, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<DodLevelDefinition> GetDefinitions() => _definitions;

    public async Task<List<DodLevelDefinition>> GetDefinitionsFromDbAsync(AppDbContext context)
    {
        var configs = await context.DodStatusConfigs
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Id)
            .ToListAsync();

        if (configs.Count == 0)
        {
            return _definitions.Select((d, idx) => new DodLevelDefinition
            {
                Id = 0,
                Level = d.Level,
                Priority = d.Priority,
                DisplayOrder = idx + 1,
                Label = d.Label,
                ShortLabel = d.ShortLabel,
                V101Label = d.V101Label,
                BgColor = d.BgColor,
                TextColor = d.TextColor,
                DefinitionVi = d.DefinitionVi,
                DefinitionEn = d.DefinitionEn,
                ActionsVi = d.ActionsVi,
                ActionsEn = d.ActionsEn,
                ProposalOptions = d.ProposalOptions,
                DefaultLabelText = d.DefaultLabelText
            }).ToList();
        }

        return configs.Select(MapConfigToDefinition).ToList();
    }

    public DodLevelDefinition MapConfigToDefinition(DodStatusConfig c)
    {
        _defByLevel.TryGetValue(c.LevelCode, out var fallback);
        return new DodLevelDefinition
        {
            Id = c.Id,
            Level = c.LevelCode,
            Priority = fallback?.Priority ?? c.DisplayOrder,
            DisplayOrder = c.DisplayOrder,
            Label = c.Label,
            ShortLabel = string.IsNullOrWhiteSpace(c.ShortLabel) ? c.Label : c.ShortLabel,
            V101Label = fallback?.V101Label ?? string.Empty,
            BgColor = c.BgColor,
            TextColor = c.TextColor,
            DefinitionVi = c.DefinitionVi ?? string.Empty,
            DefinitionEn = c.DefinitionEn ?? string.Empty,
            ActionsVi = DeserializeStringList(c.ActionsViJson),
            ActionsEn = fallback?.ActionsEn ?? new(),
            ProposalOptions = DeserializeStringList(c.ProposalOptionsJson),
            DefaultLabelText = string.IsNullOrWhiteSpace(c.DefaultLabelText) ? (c.ShortLabel ?? c.Label) : c.DefaultLabelText
        };
    }

    private static List<string> DeserializeStringList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new();
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public DodLevelDefinition GetDefinition(string? level, IReadOnlyList<DodLevelDefinition>? customDefs = null)
    {
        if (!string.IsNullOrWhiteSpace(level))
        {
            var trimmed = level.Trim();
            if (customDefs != null)
            {
                var found = customDefs.FirstOrDefault(d => string.Equals(d.Level, trimmed, StringComparison.OrdinalIgnoreCase));
                if (found != null) return found;
            }
            if (_defByLevel.TryGetValue(trimmed, out var def))
            {
                return def;
            }
        }
        return new DodLevelDefinition
        {
            Level = "UNKNOWN",
            Priority = 5,
            DisplayOrder = 99,
            Label = "Chưa có Date",
            ShortLabel = "Chưa có Date",
            V101Label = "",
            BgColor = "#E2E8F0",
            TextColor = "#475569",
            DefinitionVi = "Lô hàng chưa có thông tin Ngày sản xuất / Hạn sử dụng để tính DOD.",
            ActionsVi = new() { "Bổ sung Ngày sản xuất hoặc Hạn sử dụng của lô hàng." },
            ProposalOptions = new() { "Kiểm tra lại thông tin Date tại kho" },
            DefaultLabelText = ""
        };
    }

    public async Task<int> SeedDefaultStatusConfigsIfEmptyAsync(AppDbContext context, bool forceUpsert = false)
    {
        if (!forceUpsert && await context.DodStatusConfigs.AnyAsync())
        {
            return 0;
        }

        var existing = await context.DodStatusConfigs.ToListAsync();
        int count = 0;
        var now = DateTime.UtcNow;

        for (int i = 0; i < _definitions.Count; i++)
        {
            var d = _definitions[i];
            var match = existing.FirstOrDefault(e => string.Equals(e.LevelCode, d.Level, StringComparison.OrdinalIgnoreCase));
            var actionsJson = JsonSerializer.Serialize(d.ActionsVi);
            var proposalsJson = JsonSerializer.Serialize(d.ProposalOptions);

            if (match != null)
            {
                if (!forceUpsert) continue;
                match.DisplayOrder = i + 1;
                match.Label = d.Label;
                match.ShortLabel = d.ShortLabel;
                match.BgColor = d.BgColor;
                match.TextColor = d.TextColor;
                match.DefinitionVi = d.DefinitionVi;
                match.DefinitionEn = d.DefinitionEn;
                match.ActionsViJson = actionsJson;
                match.ProposalOptionsJson = proposalsJson;
                match.DefaultLabelText = d.DefaultLabelText;
                match.UpdatedAt = now;
                count++;
            }
            else
            {
                var entity = new DodStatusConfig
                {
                    LevelCode = d.Level,
                    DisplayOrder = i + 1,
                    Label = d.Label,
                    ShortLabel = d.ShortLabel,
                    BgColor = d.BgColor,
                    TextColor = d.TextColor,
                    DefinitionVi = d.DefinitionVi,
                    DefinitionEn = d.DefinitionEn,
                    ActionsViJson = actionsJson,
                    ProposalOptionsJson = proposalsJson,
                    DefaultLabelText = d.DefaultLabelText,
                    UpdatedAt = now
                };
                context.DodStatusConfigs.Add(entity);
                existing.Add(entity);
                count++;
            }
        }

        if (count > 0)
        {
            await context.SaveChangesAsync();
        }
        return count;
    }

    public static DateTime GetVietnamToday()
    {
        return DateTime.UtcNow.AddHours(7).Date;
    }

    public DodRule? FindMatchingRule(string? maHang, string? tenSanPham, int? productShelfLife, IReadOnlyList<DodRule> activeRules, int? assignedDodRuleId = null, string? productPackType = null, string? productPackSize = null)
    {
        if (activeRules.Count == 0) return null;

        // 1. Primary: Explicitly assigned DOD Rule on Sanpham
        if (assignedDodRuleId.HasValue && assignedDodRuleId.Value > 0)
        {
            var assigned = activeRules.FirstOrDefault(r => r.Id == assignedDodRuleId.Value);
            if (assigned != null) return assigned;
        }

        // 2. Fallback: Group rule match using Product Name + Pack Type + Pack Size + ShelfLife/Durability
        var groupRules = activeRules
            .Where(r => string.Equals(r.RuleScope, "GROUP", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (groupRules.Count == 0) groupRules = activeRules.ToList();

        var nameUpper = (tenSanPham ?? string.Empty).ToUpperInvariant();
        string? detectedPack = !string.IsNullOrWhiteSpace(productPackType)
            ? DetectPackType(productPackType.ToUpperInvariant()) ?? productPackType.Trim().ToUpperInvariant()
            : DetectPackType(nameUpper);
        string? detectedSize = !string.IsNullOrWhiteSpace(productPackSize)
            ? productPackSize.Trim().ToUpperInvariant()
            : DetectPackSize(nameUpper);

        DodRule? bestRule = null;
        int bestScore = 0;

        foreach (var rule in groupRules)
        {
            int score = 0;
            var rulePack = (rule.PackType ?? string.Empty).ToUpperInvariant();
            var ruleSize = (rule.PackSize ?? string.Empty).ToUpperInvariant();
            var ruleName = (rule.RuleName ?? string.Empty).ToUpperInvariant();

            if (!string.IsNullOrEmpty(detectedPack) && !string.IsNullOrEmpty(rulePack))
            {
                if (rulePack.Contains(detectedPack) || detectedPack.Contains(rulePack))
                    score += 30;
                else
                    continue; // Pack type mismatch disqualifies group rule
            }

            if (!string.IsNullOrEmpty(detectedSize) && !string.IsNullOrEmpty(ruleSize))
            {
                if (ruleSize.Contains(detectedSize))
                    score += 25;
            }

            if (productShelfLife.HasValue && productShelfLife.Value > 0)
            {
                if (rule.DurabilityDays == productShelfLife.Value || rule.DisposalDays == productShelfLife.Value || rule.ShelfLifeDays == productShelfLife.Value)
                    score += 25;
            }

            // Brand / keyword overlap
            foreach (var keyword in ExtractBrandKeywords(ruleName))
            {
                if (nameUpper.Contains(keyword))
                {
                    score += 20;
                    break;
                }
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestRule = rule;
            }
        }

        return bestScore >= 40 ? bestRule : null;
    }

    public DodCalculationResult Calculate(
        string? maHang,
        string? tenSanPham,
        DateTime? ngaySanXuat,
        DateTime? hanSuDung,
        int? productShelfLife,
        IReadOnlyList<DodRule> activeRules,
        DateTime? referenceDate = null,
        int? assignedDodRuleId = null,
        IReadOnlyList<DodLevelDefinition>? customDefs = null,
        string? productPackType = null,
        string? productPackSize = null)
    {
        var refDate = (referenceDate ?? GetVietnamToday()).Date;
        var matchedRule = FindMatchingRule(maHang, tenSanPham, productShelfLife, activeRules, assignedDodRuleId, productPackType, productPackSize);
        bool isAssigned = assignedDodRuleId.HasValue && matchedRule != null && matchedRule.Id == assignedDodRuleId.Value;

        int? effectiveShelfLife = null;
        if (productShelfLife.HasValue && productShelfLife.Value > 0)
            effectiveShelfLife = productShelfLife.Value;
        else if (matchedRule != null)
            effectiveShelfLife = matchedRule.DurabilityDays ?? (matchedRule.DisposalDays > 0 ? matchedRule.DisposalDays : matchedRule.ShelfLifeDays);
        else if (ngaySanXuat.HasValue && hanSuDung.HasValue)
        {
            var diff = (hanSuDung.Value.Date - ngaySanXuat.Value.Date).Days;
            if (diff > 0) effectiveShelfLife = diff;
        }

        DateTime? effectiveNsx = ngaySanXuat?.Date;
        DateTime? effectiveHsd = hanSuDung?.Date;

        if (!effectiveNsx.HasValue && effectiveHsd.HasValue && effectiveShelfLife.HasValue && effectiveShelfLife.Value > 0)
        {
            effectiveNsx = effectiveHsd.Value.AddDays(-effectiveShelfLife.Value);
        }
        if (!effectiveHsd.HasValue && effectiveNsx.HasValue && effectiveShelfLife.HasValue && effectiveShelfLife.Value > 0)
        {
            effectiveHsd = effectiveNsx.Value.AddDays(effectiveShelfLife.Value);
        }

        if (!effectiveNsx.HasValue && !effectiveHsd.HasValue)
        {
            var unk = GetDefinition("UNKNOWN", customDefs);
            return new DodCalculationResult
            {
                DodLevel = unk.Level,
                TrangThaiDOD = unk.Label,
                V101Status = unk.V101Label,
                BgColor = unk.BgColor,
                TextColor = unk.TextColor,
                ShelfLifeDays = effectiveShelfLife,
                MatchedRuleId = matchedRule?.Id,
                MatchedRuleName = matchedRule?.RuleName,
                MatchedRuleScope = isAssigned ? "ASSIGNED" : (matchedRule != null ? "AUTO" : "DEFAULT"),
                PackType = matchedRule?.PackType,
                PackSize = matchedRule?.PackSize,
                RecommendedActions = unk.ActionsVi
            };
        }

        // Determine thresholds (in days from Prod. Date)
        int normalDays;
        int focusDays;
        int clearanceDays;
        int disposalDays;

        if (matchedRule != null)
        {
            normalDays = matchedRule.NormalDays;
            focusDays = matchedRule.FocusDays;
            clearanceDays = matchedRule.ClearanceDays;
            disposalDays = matchedRule.DisposalDays > 0 ? matchedRule.DisposalDays : (matchedRule.DurabilityDays ?? matchedRule.ShelfLifeDays);
        }
        else
        {
            int sl = effectiveShelfLife ?? 180;
            if (sl <= 0) sl = 180;
            normalDays = (int)Math.Round(sl * 0.30);
            focusDays = (int)Math.Round(sl * 0.65);
            clearanceDays = (int)Math.Round(sl * 0.85);
            disposalDays = sl;
        }

        DateTime baseProdDate = effectiveNsx ?? effectiveHsd!.Value.AddDays(-disposalDays);
        DateTime normalCutoff = baseProdDate.AddDays(normalDays);
        DateTime focusCutoff = baseProdDate.AddDays(focusDays);
        DateTime clearanceCutoff = baseProdDate.AddDays(clearanceDays);
        DateTime disposalCutoff = effectiveHsd ?? baseProdDate.AddDays(disposalDays);

        string level;
        if (refDate > disposalCutoff)
            level = "WRITE_OFF";
        else if (refDate <= normalCutoff)
            level = "NORMAL";
        else if (refDate <= focusCutoff)
            level = "FOCUS";
        else if (refDate <= clearanceCutoff)
            level = "CLEARANCE";
        else
            level = "DISPOSAL";

        var def = GetDefinition(level, customDefs);
        int ageDays = (refDate - baseProdDate).Days;
        int remainingDays = (disposalCutoff - refDate).Days;
        int denom = effectiveShelfLife ?? Math.Max(1, (disposalCutoff - baseProdDate).Days);
        double remainingPct = denom > 0 ? Math.Round((double)remainingDays / denom * 100.0, 1) : 0;

        return new DodCalculationResult
        {
            DodLevel = def.Level,
            TrangThaiDOD = def.Label,
            V101Status = def.V101Label,
            BgColor = def.BgColor,
            TextColor = def.TextColor,
            NgaySanXuat = effectiveNsx,
            HanSuDung = effectiveHsd,
            ShelfLifeDays = effectiveShelfLife ?? disposalDays,
            AgeDays = ageDays,
            RemainingDays = remainingDays,
            RemainingPercent = remainingPct,
            NormalCutoffDate = normalCutoff,
            FocusCutoffDate = focusCutoff,
            ClearanceCutoffDate = clearanceCutoff,
            DisposalCutoffDate = disposalCutoff,
            NormalDays = normalDays,
            FocusDays = focusDays,
            ClearanceDays = clearanceDays,
            DisposalDays = disposalDays,
            MatchedRuleId = matchedRule?.Id,
            MatchedRuleName = matchedRule?.RuleName,
            MatchedRuleScope = isAssigned ? "ASSIGNED" : (matchedRule != null ? "AUTO" : "DEFAULT"),
            PackType = matchedRule?.PackType,
            PackSize = matchedRule?.PackSize,
            RecommendedActions = def.ActionsVi
        };
    }

    public async Task<int> SeedDefaultRulesIfEmptyAsync(AppDbContext context, bool forceUpsert = false)
    {
        // Clean up any legacy SKU-scoped rules if migrating to the 36-group DOD Rules table
        var legacySkuRules = await context.DodRules
            .Where(r => r.RuleScope == "SKU")
            .ToListAsync();
        if (legacySkuRules.Count > 0)
        {
            context.DodRules.RemoveRange(legacySkuRules);
            await context.SaveChangesAsync();
            forceUpsert = true;
        }

        if (!forceUpsert && await context.DodRules.AnyAsync())
        {
            return 0;
        }

        var seedPath = Path.Combine(AppContext.BaseDirectory, "Data", "dod_rules_seed.json");
        if (!File.Exists(seedPath))
        {
            seedPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "dod_rules_seed.json");
        }
        if (!File.Exists(seedPath))
        {
            return 0;
        }

        var json = await File.ReadAllTextAsync(seedPath);
        var seedItems = JsonSerializer.Deserialize<List<DodRuleSeedDto>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        if (seedItems == null || seedItems.Count == 0) return 0;

        var existing = await context.DodRules.ToListAsync();
        int count = 0;
        var now = DateTime.UtcNow;

        foreach (var item in seedItems)
        {
            var itemRuleName = item.RuleName?.Trim() ?? string.Empty;
            var match = existing.FirstOrDefault(e =>
                string.Equals(e.RuleName.Trim(), itemRuleName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(e.PackType?.Trim(), item.PackType?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                string.Equals(e.PackSize?.Trim(), item.PackSize?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                if (!forceUpsert) continue;
                match.RuleScope = "GROUP";
                match.MaSanPham = null;
                match.RuleName = itemRuleName;
                match.PackType = item.PackType?.Trim();
                match.PackSize = item.PackSize?.Trim();
                match.ShelfLifeDays = item.ShelfLifeDays;
                match.DurabilityDays = item.DurabilityDays;
                match.NormalDays = item.NormalDays;
                match.FocusDays = item.FocusDays;
                match.NewFocusDays = null;
                match.ClearanceDays = item.ClearanceDays;
                match.DisposalDays = item.DisposalDays;
                match.Note = item.Note;
                match.IsActive = true;
                match.UpdatedAt = now;
                count++;
            }
            else
            {
                var entity = new DodRule
                {
                    RuleScope = "GROUP",
                    MaSanPham = null,
                    RuleName = itemRuleName,
                    PackType = item.PackType?.Trim(),
                    PackSize = item.PackSize?.Trim(),
                    ShelfLifeDays = item.ShelfLifeDays,
                    DurabilityDays = item.DurabilityDays,
                    NormalDays = item.NormalDays,
                    FocusDays = item.FocusDays,
                    NewFocusDays = null,
                    ClearanceDays = item.ClearanceDays,
                    DisposalDays = item.DisposalDays,
                    Note = item.Note,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                context.DodRules.Add(entity);
                existing.Add(entity);
                count++;
            }
        }

        if (count > 0)
        {
            await context.SaveChangesAsync();
        }
        return count;
    }

    private static string? DetectPackType(string upperName)
    {
        if (upperName.Contains("BIB")) return "BIB";
        if (upperName.Contains("RGB") || upperName.Contains(" RB") || upperName.Contains("GLASS")) return "RGB";
        if (upperName.Contains("CAN") || upperName.Contains("SLEEK") || upperName.Contains(" SC ")) return "CAN";
        if (upperName.Contains("PET")) return "PET";
        return null;
    }

    private static string? DetectPackSize(string upperName)
    {
        var match = Regex.Match(upperName, @"(\d+(?:\.\d+)?)\s*(ML|L)\b");
        if (!match.Success) return null;
        return match.Groups[1].Value + match.Groups[2].Value;
    }

    private static IEnumerable<string> ExtractBrandKeywords(string ruleNameUpper)
    {
        string[] known =
        {
            "AQUARIUS ZERO", "COKE ZERO", "COKE PLUS", "COKE LIGHT", "FANTA GRAPE", "FANTA SARSI",
            "THUMS UP", "SAMURAI", "MONSTER", "TEPPY", "SPLASH", "FUZE", "GEORGIA", "NUTRIBOOST",
            "YOGURT", "DKY", "DASANI", "POST-MIX", "COKE", "SPRITE", "FANTA", "SCHWEPPES", "AQUARIUS"
        };
        foreach (var k in known)
        {
            if (ruleNameUpper.Contains(k)) yield return k;
        }
    }

    private class DodRuleSeedDto
    {
        public string RuleScope { get; set; } = "SKU";
        public string? MaSanPham { get; set; }
        public string RuleName { get; set; } = string.Empty;
        public string? PackType { get; set; }
        public string? PackSize { get; set; }
        public int ShelfLifeDays { get; set; }
        public int? DurabilityDays { get; set; }
        public int NormalDays { get; set; }
        public int FocusDays { get; set; }
        public int? NewFocusDays { get; set; }
        public int ClearanceDays { get; set; }
        public int DisposalDays { get; set; }
        public string? Note { get; set; }
    }
}
