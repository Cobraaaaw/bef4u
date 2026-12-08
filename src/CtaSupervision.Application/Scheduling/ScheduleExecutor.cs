using CtaSupervision.Application.Setpoints;
using CtaSupervision.Domain.Common;
using CtaSupervision.Domain.Points;

namespace CtaSupervision.Application.Scheduling;

public interface IScheduleExecutor
{
    /// <summary>Applique le mode du planning s'il vient de changer. Retourne le résultat, ou <c>null</c> si rien n'a été fait.</summary>
    Task<OperationResult?> RunAsync(CancellationToken cancellationToken);
}

/// <summary>Applique automatiquement le planning hebdomadaire.</summary>
public sealed class ScheduleExecutor(
    IScheduleService scheduleService,
    ISetpointService setpointService,
    ScheduleTracker tracker,
    TimeProvider timeProvider) : IScheduleExecutor
{
    public const string Actor = "Planning horaire";

    public async Task<OperationResult?> RunAsync(CancellationToken cancellationToken)
    {
        var settings = await scheduleService.GetSettingsAsync(cancellationToken).ConfigureAwait(false);
        if (!settings.IsEnabled)
        {
            tracker.Reset();
            return null;
        }

        var schedule = await scheduleService.GetScheduleAsync(cancellationToken).ConfigureAwait(false);
        var requested = schedule.ModeAt(timeProvider.GetLocalNow().DateTime);

        if (!tracker.TryRegisterChange(requested))
        {
            return null;
        }

        var result = await setpointService
            .ChangeOnBehalfAsync(PointIds.OperatingMode, (int)requested, Actor, cancellationToken)
            .ConfigureAwait(false);

        if (!result.IsSuccess)
        {
            // Échec (automate injoignable…) : on réessaiera au prochain passage.
            tracker.Reset();
        }

        return result;
    }
}
