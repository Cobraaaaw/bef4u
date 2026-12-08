using CtaSupervision.Domain.Plant;
using CtaSupervision.Domain.Points;

namespace CtaSupervision.Domain.Kpis;

/// <summary>
/// Rendement en température de la roue (EN 308) :
/// η = (T après roue − T air neuf) / (T reprise − T air neuf).
/// </summary>
/// <remarks>
/// Calculé uniquement roue à pleine vitesse et avec un écart de température suffisant :
/// sinon une simple erreur de sonde donnerait une valeur absurde.
/// </remarks>
public sealed class HeatRecoveryEfficiency : IComputedPoint
{
    public const double MinimumTemperatureDifference = 5;
    public const double MinimumWheelSpeed = 95;

    public string PointId => PointIds.HeatRecoveryEfficiency;

    public double? Compute(PlantState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.Get(PointIds.OutdoorTemperature) is not { } outdoor
            || state.Get(PointIds.ReturnTemperature) is not { } returnAir
            || state.Get(PointIds.AfterWheelTemperature) is not { } afterWheel
            || state.Get(PointIds.WheelSpeed) is not { } wheelSpeed)
        {
            return null;
        }

        var availableDifference = returnAir - outdoor;
        if (Math.Abs(availableDifference) < MinimumTemperatureDifference || wheelSpeed < MinimumWheelSpeed)
        {
            return null;
        }

        var efficiency = (afterWheel - outdoor) / availableDifference * 100;
        return Math.Clamp(efficiency, 0, 100);
    }
}
