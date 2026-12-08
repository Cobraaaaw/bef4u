using CtaSupervision.Domain.Points;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CtaSupervision.Web.Pages;

public sealed class HistoryModel(IPointCatalog catalog) : PageModel
{
    public sealed record PeriodOption(int Minutes, string Label);

    public static IReadOnlyList<PeriodOption> Periods { get; } =
    [
        new(15, "15 minutes"),
        new(60, "1 heure"),
        new(6 * 60, "6 heures"),
        new(24 * 60, "24 heures"),
        new(7 * 24 * 60, "7 jours"),
    ];

    /// <summary>Points pouvant être tracés : les valeurs continues (pas les états tout-ou-rien).</summary>
    public IReadOnlyList<PointDefinition> ChartablePoints { get; } =
        catalog.All.Where(point => !point.IsEnumerated).ToList();
}
