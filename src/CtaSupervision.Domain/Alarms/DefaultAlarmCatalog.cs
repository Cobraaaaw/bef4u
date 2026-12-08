using CtaSupervision.Domain.Alarms.Conditions;
using CtaSupervision.Domain.Points;

namespace CtaSupervision.Domain.Alarms;

/// <summary>Alarmes standard d'une CTA double flux avec roue de récupération.</summary>
public sealed class DefaultAlarmCatalog : IAlarmCatalog
{
    public const string FireAlarm = "FIRE";
    public const string SupplyFanFault = "SUPPLY_FAN_FAULT";
    public const string FrostRisk = "FROST_RISK";
    public const string SupplyFilterClogged = "SUPPLY_FILTER_CLOGGED";
    public const string WheelFault = "WHEEL_FAULT";
    public const string SupplyTemperatureDeviation = "SUPPLY_TEMP_DEVIATION";
    public const string HighCo2 = "HIGH_CO2";

    private readonly Dictionary<string, AlarmDefinition> _byCode;

    public DefaultAlarmCatalog()
    {
        var plantRunning = new DigitalCondition(PointIds.PlantRunning);

        All =
        [
            new(FireAlarm, "Alarme incendie : CTA arrêtée", AlarmSeverity.Critical,
                new DigitalCondition(PointIds.FireAlarm), TimeSpan.Zero),

            new(SupplyFanFault, "Défaut ventilateur de soufflage", AlarmSeverity.Critical,
                new DigitalCondition(PointIds.SupplyFanFault), TimeSpan.FromSeconds(5)),

            new(FrostRisk, "Risque de gel de la batterie chaude", AlarmSeverity.Critical,
                ThresholdCondition.Below(PointIds.SupplyTemperature, 5), TimeSpan.FromSeconds(10)),

            new(SupplyFilterClogged, "Filtre de soufflage encrassé", AlarmSeverity.Warning,
                ThresholdCondition.Above(PointIds.SupplyFilterPressureDrop, 250), TimeSpan.FromSeconds(10)),

            new(WheelFault, "Défaut de rotation de la roue (rendement nul)", AlarmSeverity.Warning,
                new AllOfCondition(
                    ThresholdCondition.Above(PointIds.WheelSpeed, 50),
                    ThresholdCondition.Below(PointIds.HeatRecoveryEfficiency, 20)),
                TimeSpan.FromSeconds(30)),

            new(SupplyTemperatureDeviation, "Température de soufflage hors consigne", AlarmSeverity.Warning,
                new AllOfCondition(
                    plantRunning,
                    new DeviationCondition(PointIds.SupplyTemperature, PointIds.SupplyTemperatureSetpoint, 4)),
                TimeSpan.FromMinutes(2)),

            new(HighCo2, "Taux de CO₂ élevé", AlarmSeverity.Info,
                ThresholdCondition.Above(PointIds.Co2, 1500), TimeSpan.FromMinutes(1)),
        ];

        _byCode = All.ToDictionary(alarm => alarm.Code, StringComparer.Ordinal);
    }

    public IReadOnlyList<AlarmDefinition> All { get; }

    public AlarmDefinition? Find(string code) => _byCode.GetValueOrDefault(code);
}
