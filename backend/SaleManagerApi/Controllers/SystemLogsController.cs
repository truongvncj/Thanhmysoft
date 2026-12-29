using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Models;
using SaleManagerApi.Services;

namespace SaleManagerApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SystemLogsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly SystemLogService _logService;

    public SystemLogsController(AppDbContext context, SystemLogService logService)
    {
        _context = context;
        _logService = logService;
    }

    [HttpGet]
    public async Task<IActionResult> GetLogs(
        [FromQuery] string? fromDate,
        [FromQuery] string? toDate,
        [FromQuery] string? category,
        [FromQuery] string? module,
        [FromQuery] string? actionType,
        [FromQuery] string? username,
        [FromQuery] string? docId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 10, 200);

        var query = BuildFilteredQuery(fromDate, toDate, category, module, actionType, username, docId, search, out var parsedFrom, out var parsedTo);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(l => l.CreatedAt)
            .ThenByDescending(l => l.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Thống kê tổng quan trong khoảng thời gian & bộ lọc hiện tại
        var dateRangeQuery = BuildFilteredQuery(fromDate, toDate, null, module, null, username, docId, search, out _, out _);

        var stats = await dateRangeQuery
            .GroupBy(l => 1)
            .Select(g => new
            {
                TotalLogs = g.Count(),
                LoginSuccessCount = g.Count(x => x.ActionType == "Login"),
                LoginFailedCount = g.Count(x => x.ActionType == "LoginFailed"),
                CreateCount = g.Count(x => x.ActionType == "Create"),
                UpdateCount = g.Count(x => x.ActionType == "Update"),
                DeleteCount = g.Count(x => x.ActionType == "Delete"),
                UniqueUsers = g.Select(x => x.Username).Distinct().Count()
            })
            .FirstOrDefaultAsync();

        var existingModules = await _context.SystemLogs
            .AsNoTracking()
            .Select(l => l.Module)
            .Where(m => !string.IsNullOrEmpty(m))
            .Distinct()
            .ToListAsync();

        var allModules = SystemLogService.KnownModules
            .Union(existingModules, StringComparer.OrdinalIgnoreCase)
            .OrderBy(m => m)
            .ToList();

        return Ok(new
        {
            items,
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            fromDate = parsedFrom.ToString("yyyy-MM-dd"),
            toDate = parsedTo.ToString("yyyy-MM-dd"),
            retentionDays = SystemLogService.DefaultRetentionDays,
            summary = stats ?? new
            {
                TotalLogs = 0,
                LoginSuccessCount = 0,
                LoginFailedCount = 0,
                CreateCount = 0,
                UpdateCount = 0,
                DeleteCount = 0,
                UniqueUsers = 0
            },
            modules = allModules
        });
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExportLogs(
        [FromQuery] string? fromDate,
        [FromQuery] string? toDate,
        [FromQuery] string? category,
        [FromQuery] string? module,
        [FromQuery] string? actionType,
        [FromQuery] string? username,
        [FromQuery] string? docId,
        [FromQuery] string? search)
    {
        var query = BuildFilteredQuery(fromDate, toDate, category, module, actionType, username, docId, search, out _, out _);

        var items = await query
            .OrderByDescending(l => l.CreatedAt)
            .ThenByDescending(l => l.Id)
            .Take(10000)
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost("cleanup")]
    public async Task<IActionResult> CleanupOldLogs([FromQuery] int days = SystemLogService.DefaultRetentionDays)
    {
        var retentionDays = Math.Clamp(days, 1, 365);
        var deleted = await _logService.CleanupOldLogsAsync(retentionDays);
        return Ok(new
        {
            message = $"Đã dọn {deleted} bản ghi log cũ hơn {retentionDays} ngày.",
            deletedCount = deleted,
            retentionDays
        });
    }

    private IQueryable<SystemLog> BuildFilteredQuery(
        string? fromDate,
        string? toDate,
        string? category,
        string? module,
        string? actionType,
        string? username,
        string? docId,
        string? search,
        out DateTime parsedFrom,
        out DateTime parsedTo)
    {
        var today = SystemLogService.GetVietnamNow().Date;

        if (!DateTime.TryParse(fromDate, out parsedFrom))
        {
            parsedFrom = today.AddDays(-7);
        }
        else
        {
            parsedFrom = parsedFrom.Date;
        }

        if (!DateTime.TryParse(toDate, out parsedTo))
        {
            parsedTo = today;
        }
        else
        {
            parsedTo = parsedTo.Date;
        }

        if (parsedTo < parsedFrom)
        {
            (parsedFrom, parsedTo) = (parsedTo, parsedFrom);
        }

        var startInclusive = parsedFrom;
        var endExclusive = parsedTo.AddDays(1);

        var query = _context.SystemLogs
            .AsNoTracking()
            .Where(l => l.CreatedAt >= startInclusive && l.CreatedAt < endExclusive);

        if (!string.IsNullOrWhiteSpace(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(l => l.LogCategory == category);
        }

        if (!string.IsNullOrWhiteSpace(module) && !module.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(l => l.Module == module);
        }

        if (!string.IsNullOrWhiteSpace(actionType) && !actionType.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(l => l.ActionType == actionType);
        }

        if (!string.IsNullOrWhiteSpace(username))
        {
            var u = username.Trim().ToLower();
            query = query.Where(l => l.Username.ToLower().Contains(u) || l.UserDisplayName.ToLower().Contains(u));
        }

        if (!string.IsNullOrWhiteSpace(docId))
        {
            var d = docId.Trim().ToLower();
            query = query.Where(l => l.DocId.ToLower().Contains(d));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim().ToLower();
            query = query.Where(l =>
                l.Username.ToLower().Contains(q) ||
                l.UserDisplayName.ToLower().Contains(q) ||
                l.DocId.ToLower().Contains(q) ||
                l.IpAddress.ToLower().Contains(q) ||
                l.MacAddress.ToLower().Contains(q) ||
                l.Location.ToLower().Contains(q) ||
                l.Module.ToLower().Contains(q) ||
                l.Summary.ToLower().Contains(q));
        }

        return query;
    }
}
