namespace CtaSupervision.Infrastructure.Configuration;

public enum PlantDriverKind
{
    Simulation,
}

/// <summary>Section « Plant » de la configuration : choix du pilote d'automate.</summary>
public sealed class PlantOptions
{
    public const string SectionName = "Plant";

    public PlantDriverKind Driver { get; set; } = PlantDriverKind.Simulation;
}
