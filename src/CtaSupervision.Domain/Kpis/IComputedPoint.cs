using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Domain.Kpis;

/// <summary>
/// Valeur dérivée des mesures. Retourne <c>null</c> lorsque les conditions
/// d'un calcul fiable ne sont pas réunies.
/// </summary>
public interface IComputedPoint
{
    string PointId { get; }

    double? Compute(PlantState state);
}
