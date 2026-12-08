namespace CtaSupervision.Domain.Kpis;

/// <summary>Propriétés physiques de l'air dans les conditions usuelles de ventilation.</summary>
public static class AirProperties
{
    /// <summary>Masse volumique, en kg/m³.</summary>
    public const double Density = 1.2;

    /// <summary>Chaleur massique, en kJ/(kg·K).</summary>
    public const double SpecificHeat = 1.006;

    public const double SecondsPerHour = 3600;
}
