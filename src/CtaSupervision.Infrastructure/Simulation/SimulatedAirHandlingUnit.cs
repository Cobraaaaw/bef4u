using CtaSupervision.Domain.Points;
using CtaSupervision.Infrastructure.Simulation.Control;

namespace CtaSupervision.Infrastructure.Simulation;

/// <summary>
/// Automate de CTA simulé : il conserve ses consignes, exécute sa propre régulation
/// et fait évoluer le modèle physique, indépendamment de la supervision.
/// </summary>
public sealed class SimulatedAirHandlingUnit : ISimulationControl
{
    private static readonly TimeSpan MaximumStep = TimeSpan.FromSeconds(5);

    private readonly SimulationOptions _options;
    private readonly OutdoorClimate _climate;
    private readonly AirHandlingUnitController _controller = new();
    private readonly AirHandlingUnitPhysics _physics;
    private readonly Lock _sync = new();

    private readonly Dictionary<string, double> _setpoints = new(StringComparer.Ordinal)
    {
        [PointIds.OperatingMode] = (int)OperatingMode.Comfort,
        [PointIds.SupplyTemperatureSetpoint] = 19,
        [PointIds.Co2Setpoint] = 900,
    };

    private SimulationFaults _faults;
    private DateTimeOffset? _lastStep;
    private IReadOnlyDictionary<string, double> _readings = new Dictionary<string, double>();

    public SimulatedAirHandlingUnit(SimulationOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _options = options;
        _climate = new OutdoorClimate(options);
        _physics = new AirHandlingUnitPhysics(options);
    }

    public double? OutdoorTemperatureOverride
    {
        get { lock (_sync) { return _climate.Override; } }
        set { lock (_sync) { _climate.Override = value; } }
    }

    public SimulationFaults ActiveFaults
    {
        get { lock (_sync) { return _faults; } }
    }

    public void SetFault(SimulationFaults fault, bool active)
    {
        lock (_sync)
        {
            _faults = active ? _faults | fault : _faults & ~fault;
        }
    }

    public void Write(string pointId, double value)
    {
        lock (_sync)
        {
            if (!_setpoints.ContainsKey(pointId))
            {
                throw new ArgumentException($"Le point « {pointId} » n'est pas inscriptible dans l'automate.", nameof(pointId));
            }

            _setpoints[pointId] = value;
        }
    }

    public IReadOnlyDictionary<string, double> Read()
    {
        lock (_sync)
        {
            return _readings;
        }
    }

    /// <summary>Avance la simulation jusqu'à l'instant donné (heure locale).</summary>
    public void Step(DateTimeOffset now)
    {
        lock (_sync)
        {
            var elapsed = _lastStep is { } last ? Clamp(now - last) : _options.TickInterval;
            _lastStep = now;

            var outdoor = _climate.TemperatureAt(now);
            var fireAlarm = Has(SimulationFaults.FireAlarm);
            var mode = (OperatingMode)(int)_setpoints[PointIds.OperatingMode];

            var commanded = _controller.Update(
                new ControllerInputs(
                    mode,
                    fireAlarm,
                    outdoor,
                    _physics.SupplyTemperature,
                    _physics.ReturnTemperature,
                    _setpoints[PointIds.SupplyTemperatureSetpoint],
                    _physics.Co2,
                    _setpoints[PointIds.Co2Setpoint]),
                elapsed);

            var actual = Has(SimulationFaults.SupplyFanFailure) ? commanded with { SupplyFan = 0 } : commanded;

            var physics = _physics.Step(
                new PhysicsInputs(
                    outdoor,
                    actual,
                    IsOccupied(now),
                    WheelBeltBroken: Has(SimulationFaults.WheelBeltBroken),
                    FilterClogging: Has(SimulationFaults.SupplyFilterClogging)),
                elapsed);

            _readings = BuildReadings(outdoor, commanded, physics, AirHandlingUnitController.IsRunning(mode, fireAlarm));
        }
    }

    private Dictionary<string, double> BuildReadings(
        double outdoor,
        ActuatorOutputs commanded,
        PhysicsReadings physics,
        bool running)
    {
        var readings = new Dictionary<string, double>(_setpoints, StringComparer.Ordinal)
        {
            [PointIds.OutdoorTemperature] = outdoor,
            [PointIds.AfterWheelTemperature] = physics.AfterWheelTemperature,
            [PointIds.SupplyTemperature] = physics.SupplyTemperature,
            [PointIds.ReturnTemperature] = physics.ReturnTemperature,
            [PointIds.ExhaustTemperature] = physics.ExhaustTemperature,
            [PointIds.Co2] = physics.Co2,
            [PointIds.SupplyAirflow] = physics.SupplyAirflow,
            [PointIds.SupplyFilterPressureDrop] = physics.SupplyFilterPressureDrop,
            [PointIds.PlantRunning] = ToDigital(running),
            [PointIds.SupplyFanSpeed] = commanded.SupplyFan,
            [PointIds.ExtractFanSpeed] = commanded.ExtractFan,
            [PointIds.WheelSpeed] = commanded.Wheel,
            [PointIds.HeatingValve] = commanded.HeatingValve,
            [PointIds.CoolingValve] = commanded.CoolingValve,
            [PointIds.SupplyFanFault] = ToDigital(Has(SimulationFaults.SupplyFanFailure) && commanded.SupplyFan > 0),
            [PointIds.FireAlarm] = ToDigital(Has(SimulationFaults.FireAlarm)),
        };

        return readings;
    }

    private bool Has(SimulationFaults fault) => _faults.HasFlag(fault);

    private bool IsOccupied(DateTimeOffset now) =>
        now.Hour >= _options.OccupancyStartHour && now.Hour < _options.OccupancyEndHour;

    private static TimeSpan Clamp(TimeSpan elapsed) =>
        elapsed <= TimeSpan.Zero ? TimeSpan.Zero : elapsed > MaximumStep ? MaximumStep : elapsed;

    private static double ToDigital(bool value) => value ? 1 : 0;
}
