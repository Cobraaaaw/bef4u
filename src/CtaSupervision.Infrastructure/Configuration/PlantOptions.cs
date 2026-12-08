namespace CtaSupervision.Infrastructure.Configuration;

public enum PlantDriverKind
{
    /// <summary>Automate simulé en mémoire (démonstration, développement).</summary>
    Simulation,

    /// <summary>Automate réel joint en Modbus TCP (section « Modbus »).</summary>
    Modbus,
}

/// <summary>Section « Plant » de la configuration : choix du pilote d'automate.</summary>
public sealed class PlantOptions
{
    public const string SectionName = "Plant";

    public PlantDriverKind Driver { get; set; } = PlantDriverKind.Simulation;
}
