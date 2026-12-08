using CtaSupervision.Application.Alarms;
using CtaSupervision.Application.Monitoring;

namespace CtaSupervision.Web.Workers;

/// <summary>Boucle de supervision : un cycle de lecture de l'automate à chaque intervalle.</summary>
public sealed partial class PlantPollingWorker(
    IServiceScopeFactory scopeFactory,
    MonitoringOptions options,
    TimeProvider timeProvider,
    ILogger<PlantPollingWorker> logger) : PeriodicScopedWorker(scopeFactory, timeProvider, logger)
{
    private bool? _communicationOk;

    protected override TimeSpan Interval => options.PollingInterval;

    protected override Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IAlarmService>().CloseOrphanedAlarmsAsync(cancellationToken);

    protected override async Task RunOnceAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var snapshot = await services.GetRequiredService<IPlantMonitor>()
            .RunCycleAsync(cancellationToken)
            .ConfigureAwait(false);

        ReportCommunicationChange(snapshot.State.IsCommunicationOk);
    }

    private void ReportCommunicationChange(bool communicationOk)
    {
        if (_communicationOk == communicationOk)
        {
            return;
        }

        _communicationOk = communicationOk;
        if (communicationOk)
        {
            LogCommunicationRestored();
        }
        else
        {
            LogCommunicationLost();
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Communication avec l'automate établie.")]
    private partial void LogCommunicationRestored();

    [LoggerMessage(Level = LogLevel.Warning, Message = "Communication avec l'automate perdue : les valeurs affichées sont périmées.")]
    private partial void LogCommunicationLost();
}
