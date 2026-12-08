using CtaSupervision.Domain.Points;

namespace CtaSupervision.Domain.Scheduling;

/// <summary>
/// Plage horaire hebdomadaire : de <see cref="Start"/> (inclus) à <see cref="End"/> (exclu),
/// le jour donné, la CTA fonctionne dans le mode indiqué.
/// </summary>
public sealed record ScheduleSlot(long Id, DayOfWeek Day, TimeOnly Start, TimeOnly End, OperatingMode Mode)
{
    public bool Contains(DayOfWeek day, TimeOnly time) => day == Day && time >= Start && time < End;

    public bool Overlaps(ScheduleSlot other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return other.Day == Day && other.Start < End && Start < other.End;
    }
}
