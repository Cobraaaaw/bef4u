using CtaSupervision.Infrastructure.Simulation.Control;

namespace CtaSupervision.Infrastructure.Simulation;

/// <summary>Conditions extérieures et état des organes pour un pas de calcul.</summary>
public readonly record struct PhysicsInputs(
    double OutdoorTemperature,
    ActuatorOutputs Actuators,
    bool IsOccupied,
    bool WheelBeltBroken,
    bool FilterClogging);

/// <summary>Grandeurs physiques produites par le modèle.</summary>
public readonly record struct PhysicsReadings(
    double AfterWheelTemperature,
    double SupplyTemperature,
    double ReturnTemperature,
    double ExhaustTemperature,
    double Co2,
    double SupplyAirflow,
    double SupplyFilterPressureDrop);

/// <summary>
/// Modèle physique simplifié de la CTA et du local desservi.
/// Volontairement rapide (constantes de temps courtes) pour une démonstration lisible.
/// </summary>
public sealed class AirHandlingUnitPhysics(SimulationOptions options)
{
    private const double HeatingCoilMaxRise = 25;
    private const double CoolingCoilMaxDrop = 18;
    private const double MinimumCoolingCoilOutlet = 7;
    private const double FanHeatGain = 0.5;

    private const double OutdoorCo2 = 420;
    private const double OccupiedCo2GenerationPerSecond = 0.5;
    private const double Co2DilutionSeconds = 600;

    private const double CleanFilterPressureDrop = 150;
    private const double CloggingRatePerSecond = 2;

    private const double VentilationTimeConstantSeconds = 600;
    private const double EnvelopeLossTimeConstantSeconds = 7200;
    private const double OccupiedInternalGainPerSecond = 0.0006;

    private readonly FirstOrderLag _afterWheel = new(TimeSpan.FromSeconds(15), options.MeanOutdoorTemperature);
    private readonly FirstOrderLag _supply = new(TimeSpan.FromSeconds(20), options.MeanOutdoorTemperature);

    private double _room = 20;
    private double _co2 = 600;
    private double _filterClogging;

    public double ReturnTemperature => _room;

    public double Co2 => _co2;

    public double SupplyTemperature => _supply.Value;

    public PhysicsReadings Step(PhysicsInputs inputs, TimeSpan elapsed)
    {
        var seconds = elapsed.TotalSeconds;
        var outdoor = inputs.OutdoorTemperature;
        var actuators = inputs.Actuators;
        var airflowRatio = actuators.SupplyFan / 100;

        var wheelEfficiency = inputs.WheelBeltBroken ? 0 : options.NominalWheelEfficiency * actuators.Wheel / 100;
        var afterWheel = _afterWheel.Update(outdoor + (wheelEfficiency * (_room - outdoor)), elapsed);

        var heated = afterWheel + (HeatingCoilMaxRise * actuators.HeatingValve / 100);
        var coilOutlet = CoolingCoilOutlet(heated, actuators.CoolingValve);
        var fanHeat = airflowRatio > 0 ? FanHeatGain : 0;
        var supply = _supply.Update(coilOutlet + fanHeat, elapsed);

        UpdateRoom(supply, outdoor, airflowRatio, inputs.IsOccupied, seconds);
        UpdateCo2(airflowRatio, inputs.IsOccupied, seconds);
        _filterClogging = inputs.FilterClogging ? _filterClogging + (CloggingRatePerSecond * seconds) : 0;

        return new PhysicsReadings(
            AfterWheelTemperature: afterWheel,
            SupplyTemperature: supply,
            ReturnTemperature: _room,
            ExhaustTemperature: _room - (wheelEfficiency * (_room - outdoor)),
            Co2: _co2,
            SupplyAirflow: airflowRatio * options.NominalAirflow,
            SupplyFilterPressureDrop: (CleanFilterPressureDrop * airflowRatio * airflowRatio) + (_filterClogging * airflowRatio));
    }

    /// <summary>La batterie froide ne peut pas descendre l'air sous la température de l'eau glacée.</summary>
    private static double CoolingCoilOutlet(double inlet, double valveOpening)
    {
        var cooled = inlet - (CoolingCoilMaxDrop * valveOpening / 100);
        return Math.Max(cooled, Math.Min(inlet, MinimumCoolingCoilOutlet));
    }

    private void UpdateRoom(double supply, double outdoor, double airflowRatio, bool occupied, double seconds)
    {
        var ventilation = (supply - _room) * airflowRatio / VentilationTimeConstantSeconds;
        var envelopeLoss = (outdoor - _room) / EnvelopeLossTimeConstantSeconds;
        var internalGains = occupied ? OccupiedInternalGainPerSecond : 0;
        _room += (ventilation + envelopeLoss + internalGains) * seconds;
    }

    private void UpdateCo2(double airflowRatio, bool occupied, double seconds)
    {
        var generation = occupied ? OccupiedCo2GenerationPerSecond : 0;
        var dilution = airflowRatio * (_co2 - OutdoorCo2) / Co2DilutionSeconds;
        _co2 = Math.Max(OutdoorCo2, _co2 + ((generation - dilution) * seconds));
    }
}
