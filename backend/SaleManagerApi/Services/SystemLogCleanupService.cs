namespace SaleManagerApi.Services;

/// <summary>
/// Tự động dọn dẹp SystemLog cũ hơn 30 ngày (~1 tháng).
/// </summary>
public class SystemLogCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SystemLogCleanupService> _logger;

    public SystemLogCleanupService(IServiceScopeFactory scopeFactory, ILogger<SystemLogCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Chờ ứng dụng khởi động ổn định
        await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var logService = scope.ServiceProvider.GetRequiredService<SystemLogService>();
                var deleted = await logService.CleanupOldLogsAsync(SystemLogService.DefaultRetentionDays);
                if (deleted > 0)
                {
                    _logger.LogInformation("Đã tự động dọn {Count} bản ghi SystemLog cũ hơn {Days} ngày.", deleted, SystemLogService.DefaultRetentionDays);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Lỗi khi dọn dẹp SystemLog định kỳ.");
            }

            await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
        }
    }
}
