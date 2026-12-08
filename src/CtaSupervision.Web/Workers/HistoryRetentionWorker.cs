using CtaSupervision.Application.History;
using CtaSupervision.Application.Monitoring;

namespace CtaSupervision.Web.Workers;

/// <summary>Purge périodiquement l'historique des mesures au-delà de la durée de rétention.</summary>
public sealed partial class HistoryRetentionWorker(
    IServiceScopeFactory scopeFactory,
    MonitoringOptions options,
    TimeProvider timeProvider,
    ILogger<HistoryRetentionWorker> logger) : PeriodicScopedWorker(scopeFactory, timeProvider, logger)
{
    protected override TimeSpan Interval => options.RetentionInterval;

    protected override async Task RunOnceAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var deleted = await services.GetRequiredService<IHistoryRetentionService>()
            .PurgeExpiredAsync(cancellationToken)
            .ConfigureAwait(false);

        if (deleted > 0)
        {
            LogPurged(deleted, options.HistoryRetention.TotalDays);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "{Count} mesures de plus de {Days} jours supprimées de l'historique.")]
    private partial void LogPurged(int count, double days);
}
