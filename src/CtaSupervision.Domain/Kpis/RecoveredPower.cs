using CtaSupervision.Domain.Plant;
using CtaSupervision.Domain.Points;

namespace CtaSupervision.Domain.Kpis;

/// <summary>
/// Puissance récupérée par la roue, en kW : P = ρ · qv · cp · |T après roue − T air neuf|.
/// Chaleur récupérée en hiver, fraîcheur récupérée en été.
/// </summary>
public sealed class RecoveredPower : IComputedPoint
{
    public string PointId => PointIds.RecoveredPower;

    public double? Compute(PlantState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.Get(PointIds.OutdoorTemperature) is not { } outdoor
            || state.Get(PointIds.AfterWheelTemperature) is not { } afterWheel
            || state.Get(PointIds.SupplyAirflow) is not { } airflowCubicMetersPerHour)
        {
            return null;
        }

        var volumeFlow = airflowCubicMetersPerHour / AirProperties.SecondsPerHour;
        return AirProperties.Density * volumeFlow * AirProperties.SpecificHeat * Math.Abs(afterWheel - outdoor);
    }
}
