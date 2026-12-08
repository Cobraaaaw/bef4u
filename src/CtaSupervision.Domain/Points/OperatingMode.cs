namespace CtaSupervision.Domain.Points;

/// <summary>Modes de fonctionnement de la CTA.</summary>
public enum OperatingMode
{
    /// <summary>Ventilateurs arrêtés ; seule la protection antigel reste active.</summary>
    Off = 0,

    /// <summary>Occupation : consigne nominale et débit piloté par le CO₂.</summary>
    Comfort = 1,

    /// <summary>Inoccupation : consigne abaissée et débit plafonné.</summary>
    Economy = 2,
}
