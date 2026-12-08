using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Domain.Alarms.Conditions;

/// <summary>Active lorsqu'un point tout-ou-rien vaut 1 (défaut, contact d'alarme…).</summary>
public sealed class DigitalCondition(string pointId) : IAlarmCondition
{
    private const double OnThreshold = 0.5;

    public bool IsMet(PlantState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        return state.Get(pointId) is >= OnThreshold;
    }
}
