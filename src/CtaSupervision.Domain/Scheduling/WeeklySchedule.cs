using CtaSupervision.Domain.Common;
using CtaSupervision.Domain.Points;

namespace CtaSupervision.Domain.Scheduling;

/// <summary>
/// Programme hebdomadaire : le mode demandé est celui de la plage en cours,
/// ou le mode d'inoccupation en dehors de toute plage.
/// </summary>
public sealed class WeeklySchedule(IReadOnlyCollection<ScheduleSlot> slots, OperatingMode unoccupiedMode)
{
    public IReadOnlyCollection<ScheduleSlot> Slots { get; } = slots ?? throw new ArgumentNullException(nameof(slots));

    public OperatingMode UnoccupiedMode { get; } = unoccupiedMode;

    public OperatingMode ModeAt(DateTime localTime)
    {
        var time = TimeOnly.FromDateTime(localTime);
        return Slots.FirstOrDefault(slot => slot.Contains(localTime.DayOfWeek, time))?.Mode ?? UnoccupiedMode;
    }

    /// <summary>Vérifie qu'une nouvelle plage est cohérente et ne chevauche aucune plage existante.</summary>
    public OperationResult CanAdd(ScheduleSlot candidate)
    {
        ArgumentNullException.ThrowIfNull(candidate);

        if (candidate.Start >= candidate.End)
        {
            return OperationResult.Failure("L'heure de fin doit être postérieure à l'heure de début (une plage ne passe pas minuit).");
        }

        if (!Enum.IsDefined(candidate.Mode))
        {
            return OperationResult.Failure("Le mode choisi n'existe pas.");
        }

        return Slots.Any(candidate.Overlaps)
            ? OperationResult.Failure("Cette plage chevauche une plage existante le même jour.")
            : OperationResult.Success();
    }
}
