namespace CtaSupervision.Infrastructure.Simulation;

/// <summary>Paramètres du simulateur (section « Simulation » de la configuration).</summary>
public sealed class SimulationOptions
{
    public const string SectionName = "Simulation";

    /// <summary>Température extérieure moyenne de la journée, en °C.</summary>
    public double MeanOutdoorTemperature { get; set; } = 4;

    /// <summary>Amplitude de la variation jour/nuit autour de la moyenne, en K.</summary>
    public double OutdoorTemperatureAmplitude { get; set; } = 3;

    /// <summary>Débit d'air à 100 % de vitesse ventilateur, en m³/h.</summary>
    public double NominalAirflow { get; set; } = 10_000;

    /// <summary>Rendement de la roue à pleine vitesse (0 à 1).</summary>
    public double NominalWheelEfficiency { get; set; } = 0.78;

    /// <summary>Pas de calcul du modèle.</summary>
    public TimeSpan TickInterval { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>Heure de début d'occupation du bâtiment (incluse).</summary>
    public int OccupancyStartHour { get; set; } = 7;

    /// <summary>Heure de fin d'occupation du bâtiment (exclue).</summary>
    public int OccupancyEndHour { get; set; } = 19;
}
