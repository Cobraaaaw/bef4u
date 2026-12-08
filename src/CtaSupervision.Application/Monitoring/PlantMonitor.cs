using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Alarms;
using CtaSupervision.Application.Models;

namespace CtaSupervision.Application.Monitoring;

public interface IPlantMonitor
{
    /// <summary>Exécute un cycle de supervision complet.</summary>
    Task<PlantSnapshot> RunCycleAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Orchestration d'un cycle : lecture de l'automate, alarmes, historique,
/// mise à jour du dernier état connu puis diffusion aux clients.
/// </summary>
public sealed class PlantMonitor(
    PlantStateReader reader,
    AlarmProcessor alarmProcessor,
    HistoryRecorder historyRecorder,
    IPlantSnapshotStore store,
    IPlantSnapshotNotifier notifier) : IPlantMonitor
{
    public async Task<PlantSnapshot> RunCycleAsync(CancellationToken cancellationToken)
    {
        var state = await reader.ReadAsync(cancellationToken).ConfigureAwait(false);
        var activeAlarms = await alarmProcessor.ProcessAsync(state, cancellationToken).ConfigureAwait(false);
        await historyRecorder.RecordAsync(state, cancellationToken).ConfigureAwait(false);

        var snapshot = new PlantSnapshot(state, activeAlarms);
        store.Update(snapshot);
        await notifier.PublishAsync(snapshot, cancellationToken).ConfigureAwait(false);

        return snapshot;
    }
}
