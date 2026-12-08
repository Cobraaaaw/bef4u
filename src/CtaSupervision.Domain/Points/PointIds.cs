namespace CtaSupervision.Domain.Points;

/// <summary>Identifiants des points de la CTA, partagés par toutes les couches.</summary>
public static class PointIds
{
    // Mesures
    public const string OutdoorTemperature = "OutdoorTemperature";
    public const string AfterWheelTemperature = "AfterWheelTemperature";
    public const string SupplyTemperature = "SupplyTemperature";
    public const string ReturnTemperature = "ReturnTemperature";
    public const string ExhaustTemperature = "ExhaustTemperature";
    public const string Co2 = "Co2";
    public const string SupplyAirflow = "SupplyAirflow";
    public const string SupplyFilterPressureDrop = "SupplyFilterPressureDrop";

    // États
    public const string PlantRunning = "PlantRunning";
    public const string SupplyFanSpeed = "SupplyFanSpeed";
    public const string ExtractFanSpeed = "ExtractFanSpeed";
    public const string WheelSpeed = "WheelSpeed";
    public const string HeatingValve = "HeatingValve";
    public const string CoolingValve = "CoolingValve";
    public const string SupplyFanFault = "SupplyFanFault";
    public const string FireAlarm = "FireAlarm";

    // Consignes
    public const string OperatingMode = "OperatingMode";
    public const string SupplyTemperatureSetpoint = "SupplyTemperatureSetpoint";
    public const string Co2Setpoint = "Co2Setpoint";

    // Valeurs calculées
    public const string HeatRecoveryEfficiency = "HeatRecoveryEfficiency";
    public const string RecoveredPower = "RecoveredPower";
}
