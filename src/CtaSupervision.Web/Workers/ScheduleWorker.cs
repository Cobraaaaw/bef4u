using CtaSupervision.Application.Monitoring;
using CtaSupervision.Application.Scheduling;

namespace CtaSupervision.Web.Workers;

/// <summary>Vérifie régulièrement le planning et applique le mode demandé lors d'un changement de plage.</summary>
public sealed partial class ScheduleWorker(
    IServiceScopeFactory scopeFactory,
    MonitoringOptions options,
    TimeProvider timeProvider,
    ILogger<ScheduleWorker> logger) : PeriodicScopedWorker(scopeFactory, timeProvider, logger)
{
    protected override TimeSpan Interval => options.ScheduleInterval;

    protected override async Task RunOnceAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var result = await services.GetRequiredService<IScheduleExecutor>()
            .RunAsync(cancellationToken)
            .ConfigureAwait(false);

        if (result is { IsSuccess: false })
        {
            LogScheduleNotApplied(result.Error);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Le planning n'a pas pu être appliqué : {Reason}")]
    private partial void LogScheduleNotApplied(string? reason);
}
