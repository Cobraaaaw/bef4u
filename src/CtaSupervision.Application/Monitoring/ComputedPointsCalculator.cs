using CtaSupervision.Domain.Kpis;
using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Application.Monitoring;

/// <summary>Complète un état avec toutes les valeurs calculées disponibles.</summary>
public sealed class ComputedPointsCalculator(IEnumerable<IComputedPoint> computedPoints)
{
    private readonly IReadOnlyList<IComputedPoint> _computedPoints = computedPoints.ToList();

    public PlantState Enrich(PlantState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        var computed = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var point in _computedPoints)
        {
            if (point.Compute(state) is { } value)
            {
                computed[point.PointId] = value;
            }
        }

        return state.With(computed);
    }
}
