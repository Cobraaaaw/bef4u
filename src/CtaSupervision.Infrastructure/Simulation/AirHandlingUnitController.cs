using CtaSupervision.Domain.Points;
using CtaSupervision.Infrastructure.Simulation.Control;

namespace CtaSupervision.Infrastructure.Simulation;

/// <summary>Grandeurs lues par la régulation de l'automate simulé.</summary>
public readonly record struct ControllerInputs(
    OperatingMode Mode,
    bool FireAlarm,
    double OutdoorTemperature,
    double SupplyTemperature,
    double ReturnTemperature,
    double SupplyTemperatureSetpoint,
    double Co2,
    double Co2Setpoint);

/// <summary>
/// Régulation embarquée dans l'automate simulé : température de soufflage
/// (séquence roue → batterie) et débit d'air piloté par le CO₂.
/// </summary>
public sealed class AirHandlingUnitController
{
    public const double EconomySetback = 3;
    public const double EconomyFanLimit = 50;
    public const double MinimumFanSpeed = 30;
    public const double FrostProtectionOutdoorThreshold = 3;
    public const double FrostProtectionValveOpening = 30;

    private readonly PiController _temperatureLoop = new(
        gain: 8, integralTime: TimeSpan.FromSeconds(40), min: -100, max: 100, initialOutput: 0);

    private readonly PiController _airQualityLoop = new(
        gain: 0.1, integralTime: TimeSpan.FromSeconds(60), min: MinimumFanSpeed, max: 100, initialOutput: MinimumFanSpeed);

    public static bool IsRunning(OperatingMode mode, bool fireAlarm) => mode != OperatingMode.Off && !fireAlarm;

    public ActuatorOutputs Update(ControllerInputs inputs, TimeSpan elapsed)
    {
        if (!IsRunning(inputs.Mode, inputs.FireAlarm))
        {
            _temperatureLoop.Reset();
            _airQualityLoop.Reset();
            return FrostProtection(inputs.OutdoorTemperature);
        }

        var isEconomy = inputs.Mode == OperatingMode.Economy;
        var setpoint = inputs.SupplyTemperatureSetpoint - (isEconomy ? EconomySetback : 0);

        var demand = _temperatureLoop.Update(setpoint - inputs.SupplyTemperature, elapsed);
        var sequence = HvacSequence.Resolve(demand, inputs.OutdoorTemperature, inputs.ReturnTemperature);

        var fanSpeed = _airQualityLoop.Update(inputs.Co2 - inputs.Co2Setpoint, elapsed);
        if (isEconomy)
        {
            fanSpeed = Math.Min(fanSpeed, EconomyFanLimit);
        }

        return new ActuatorOutputs(fanSpeed, fanSpeed, sequence.Wheel, sequence.HeatingValve, sequence.CoolingValve);
    }

    /// <summary>CTA à l'arrêt : la vanne chaude reste entrouverte par temps froid pour éviter le gel.</summary>
    private static ActuatorOutputs FrostProtection(double outdoorTemperature) =>
        outdoorTemperature < FrostProtectionOutdoorThreshold
            ? ActuatorOutputs.Stopped with { HeatingValve = FrostProtectionValveOpening }
            : ActuatorOutputs.Stopped;
}
