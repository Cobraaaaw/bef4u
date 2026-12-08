using CtaSupervision.Application.Alarms;
using CtaSupervision.Application.Monitoring;

namespace CtaSupervision.Web.Workers;

/// <summary>
/// Boucle de supervision : exécute un cycle à intervalle régulier.
/// Une erreur isolée est journalisée sans arrêter la boucle.
/// </summary>
public sealed partial class PlantPollingWorker(
    IServiceScopeFactory scopeFactory,
    MonitoringOptions options,
    TimeProvider timeProvider,
    ILogger<PlantPollingWorker> logger) : BackgroundService
{
    private bool? _communicationOk;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await CloseOrphanedAlarmsAsync(stoppingToken).ConfigureAwait(false);

        using var timer = new PeriodicTimer(options.PollingInterval, timeProvider);
        do
        {
            await RunCycleSafelyAsync(stoppingToken).ConfigureAwait(false);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false));
    }

    private async Task CloseOrphanedAlarmsAsync(CancellationToken cancellationToken)
    {
        var scope = scopeFactory.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            await scope.ServiceProvider.GetRequiredService<IAlarmService>()
                .CloseOrphanedAlarmsAsync(cancellationToken)
                .ConfigureAwait(false);
        }
    }

    private async Task RunCycleSafelyAsync(CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopeFactory.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                var snapshot = await scope.ServiceProvider.GetRequiredService<IPlantMonitor>()
                    .RunCycleAsync(cancellationToken)
                    .ConfigureAwait(false);

                ReportCommunicationChange(snapshot.State.IsCommunicationOk);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogCycleFailed(exception);
        }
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

    [LoggerMessage(Level = LogLevel.Error, Message = "Échec d'un cycle de supervision.")]
    private partial void LogCycleFailed(Exception exception);
}
