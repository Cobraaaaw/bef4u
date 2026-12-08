namespace CtaSupervision.Domain.Scheduling;

/// <summary>Ordre des jours de la semaine en usage en Europe (lundi d'abord).</summary>
public static class WeekDays
{
    public static IReadOnlyList<DayOfWeek> MondayFirst { get; } =
    [
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday,
        DayOfWeek.Saturday,
        DayOfWeek.Sunday,
    ];

    /// <summary>Rang du jour dans la semaine, de 0 (lundi) à 6 (dimanche).</summary>
    public static int OrderOf(DayOfWeek day) => ((int)day + 6) % 7;
}
