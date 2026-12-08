using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Domain.Alarms.Conditions;

public enum Comparison
{
    Above,
    Below,
}

/// <summary>Active lorsqu'un point dépasse un seuil (strictement).</summary>
public sealed class ThresholdCondition(string pointId, Comparison comparison, double threshold) : IAlarmCondition
{
    public bool IsMet(PlantState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        return state.Get(pointId) is { } value && comparison switch
        {
            Comparison.Above => value > threshold,
            Comparison.Below => value < threshold,
            _ => throw new InvalidOperationException($"Comparaison non gérée : {comparison}."),
        };
    }

    public static ThresholdCondition Above(string pointId, double threshold) => new(pointId, Comparison.Above, threshold);

    public static ThresholdCondition Below(string pointId, double threshold) => new(pointId, Comparison.Below, threshold);
}
