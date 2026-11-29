using FinTrack.API.Common;
using FinTrack.API.Services;

namespace FinTrack.API.BackgroundJobs;

/// <summary>
/// Executes due recurring schedules. A schedule row alone does nothing - this worker does the work.
/// Each tick uses its own DI scope (own unit of work / connection).
/// </summary>
public class RecurringTransactionWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<RecurringTransactionWorker> _logger;

    public RecurringTransactionWorker(IServiceScopeFactory scopeFactory, IConfiguration config, ILogger<RecurringTransactionWorker> logger)
    {
        _scopeFactory = scopeFactory; _config = config; _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_config.GetValue("RecurringProcessing:Enabled", true)) return;

        var interval = TimeSpan.FromMinutes(Math.Max(1, _config.GetValue("RecurringProcessing:IntervalMinutes", 60)));
        using var timer = new PeriodicTimer(interval);

        do
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var service = scope.ServiceProvider.GetRequiredService<IRecurringTransactionService>();
                var created = await service.ProcessDueAsync(Clock.Today, stoppingToken);
                if (created > 0) _logger.LogInformation("Recurring job created {Count} transaction(s).", created);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Recurring transaction job failed.");
            }
        }
        while (await SafeWaitAsync(timer, stoppingToken));
    }

    private static async Task<bool> SafeWaitAsync(PeriodicTimer timer, CancellationToken ct)
    {
        try { return await timer.WaitForNextTickAsync(ct); }
        catch (OperationCanceledException) { return false; }
    }
}
