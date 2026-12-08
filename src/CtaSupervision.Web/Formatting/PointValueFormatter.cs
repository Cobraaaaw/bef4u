using System.Globalization;
using CtaSupervision.Domain.Points;

namespace CtaSupervision.Web.Formatting;

/// <summary>
/// Mise en forme des valeurs pour l'affichage (unité, décimales, libellés d'options).
/// Unique point de formatage : le serveur l'utilise pour les pages et pour le temps réel.
/// </summary>
public sealed class PointValueFormatter(IPointCatalog catalog)
{
    public const string MissingValue = "—";

    public static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("fr-BE");

    public string Format(string pointId, double? value)
    {
        if (value is not { } number || catalog.Find(pointId) is not { } point)
        {
            return MissingValue;
        }

        if (point.IsEnumerated)
        {
            return point.Options.TryGetValue((int)Math.Round(number), out var label) ? label : MissingValue;
        }

        var formatted = number.ToString($"N{point.Decimals}", DisplayCulture);
        return string.IsNullOrEmpty(point.Unit) ? formatted : $"{formatted} {point.Unit}";
    }

    public static string FormatDay(DayOfWeek day) =>
        DisplayCulture.TextInfo.ToTitleCase(DisplayCulture.DateTimeFormat.GetDayName(day));

    public static string FormatTime(TimeOnly time) => time.ToString("HH:mm", DisplayCulture);

    public static string FormatTimestamp(DateTimeOffset timestamp) =>
        timestamp.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss", DisplayCulture);
}
