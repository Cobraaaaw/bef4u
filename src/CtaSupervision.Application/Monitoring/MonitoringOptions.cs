namespace CtaSupervision.Application.Monitoring;

/// <summary>Rythmes de la supervision (section « Monitoring » de la configuration).</summary>
public sealed class MonitoringOptions
{
    public const string SectionName = "Monitoring";

    /// <summary>Intervalle de lecture de l'automate.</summary>
    public TimeSpan PollingInterval { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary>Intervalle d'enregistrement de l'historique.</summary>
    public TimeSpan HistoryInterval { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>Intervalle de vérification du planning horaire.</summary>
    public TimeSpan ScheduleInterval { get; set; } = TimeSpan.FromSeconds(30);
}
