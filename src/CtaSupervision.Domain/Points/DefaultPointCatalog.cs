namespace CtaSupervision.Domain.Points;

/// <summary>
/// Catalogue des points d'une CTA double flux avec roue de récupération,
/// batterie chaude et batterie froide.
/// </summary>
public sealed class DefaultPointCatalog : IPointCatalog
{
    private const string Celsius = "°C";
    private const string Percent = "%";

    private static readonly IReadOnlyDictionary<int, string> OnOff = new Dictionary<int, string>
    {
        [0] = "Non",
        [1] = "Oui",
    };

    private static readonly IReadOnlyDictionary<int, string> Modes = new Dictionary<int, string>
    {
        [(int)OperatingMode.Off] = "Arrêt",
        [(int)OperatingMode.Comfort] = "Confort",
        [(int)OperatingMode.Economy] = "Réduit",
    };

    private readonly Dictionary<string, PointDefinition> _byId;

    public DefaultPointCatalog()
    {
        All =
        [
            new(PointIds.OutdoorTemperature, "Température air neuf", Celsius, PointKind.Measurement),
            new(PointIds.AfterWheelTemperature, "Température après roue", Celsius, PointKind.Measurement),
            new(PointIds.SupplyTemperature, "Température de soufflage", Celsius, PointKind.Measurement),
            new(PointIds.ReturnTemperature, "Température de reprise", Celsius, PointKind.Measurement),
            new(PointIds.ExhaustTemperature, "Température de rejet", Celsius, PointKind.Measurement),
            new(PointIds.Co2, "CO₂ reprise", "ppm", PointKind.Measurement, decimals: 0),
            new(PointIds.SupplyAirflow, "Débit de soufflage", "m³/h", PointKind.Measurement, decimals: 0),
            new(PointIds.SupplyFilterPressureDrop, "Perte de charge filtre soufflage", "Pa", PointKind.Measurement, decimals: 0),

            new(PointIds.PlantRunning, "CTA en marche", string.Empty, PointKind.State, decimals: 0, options: OnOff),
            new(PointIds.SupplyFanSpeed, "Ventilateur de soufflage", Percent, PointKind.State, decimals: 0),
            new(PointIds.ExtractFanSpeed, "Ventilateur de reprise", Percent, PointKind.State, decimals: 0),
            new(PointIds.WheelSpeed, "Vitesse de la roue", Percent, PointKind.State, decimals: 0),
            new(PointIds.HeatingValve, "Vanne batterie chaude", Percent, PointKind.State, decimals: 0),
            new(PointIds.CoolingValve, "Vanne batterie froide", Percent, PointKind.State, decimals: 0),
            new(PointIds.SupplyFanFault, "Défaut ventilateur soufflage", string.Empty, PointKind.State, decimals: 0, options: OnOff),
            new(PointIds.FireAlarm, "Alarme incendie", string.Empty, PointKind.State, decimals: 0, options: OnOff),

            new(PointIds.OperatingMode, "Mode de fonctionnement", string.Empty, PointKind.Setpoint, decimals: 0, options: Modes),
            new(PointIds.SupplyTemperatureSetpoint, "Consigne de soufflage", Celsius, PointKind.Setpoint, range: new ValueRange(14, 28)),
            new(PointIds.Co2Setpoint, "Consigne de CO₂", "ppm", PointKind.Setpoint, decimals: 0, range: new ValueRange(600, 1500)),

            new(PointIds.HeatRecoveryEfficiency, "Rendement de la roue", Percent, PointKind.Computed, decimals: 0),
            new(PointIds.RecoveredPower, "Puissance récupérée", "kW", PointKind.Computed),
        ];

        _byId = All.ToDictionary(point => point.Id, StringComparer.Ordinal);
    }

    public IReadOnlyList<PointDefinition> All { get; }

    public PointDefinition? Find(string pointId) => _byId.GetValueOrDefault(pointId);
}
