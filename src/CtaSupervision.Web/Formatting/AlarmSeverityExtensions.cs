using CtaSupervision.Domain.Alarms;

namespace CtaSupervision.Web.Formatting;

public static class AlarmSeverityExtensions
{
    public static string ToLabel(this AlarmSeverity severity) => severity switch
    {
        AlarmSeverity.Critical => "Critique",
        AlarmSeverity.Warning => "Avertissement",
        AlarmSeverity.Info => "Information",
        _ => severity.ToString(),
    };

    /// <summary>Classe Bootstrap du badge associé au niveau de gravité.</summary>
    public static string ToBadgeClass(this AlarmSeverity severity) => severity switch
    {
        AlarmSeverity.Critical => "text-bg-danger",
        AlarmSeverity.Warning => "text-bg-warning",
        _ => "text-bg-info",
    };
}
