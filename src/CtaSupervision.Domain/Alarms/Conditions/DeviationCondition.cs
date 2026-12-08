using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Domain.Alarms.Conditions;

/// <summary>Active lorsque l'écart entre une mesure et sa référence dépasse une tolérance.</summary>
public sealed class DeviationCondition(string measuredPointId, string referencePointId, double tolerance) : IAlarmCondition
{
    public bool IsMet(PlantState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        return state.Get(measuredPointId) is { } measured
               && state.Get(referencePointId) is { } reference
               && Math.Abs(measured - reference) > tolerance;
    }
}
