using CtaSupervision.Domain.Points;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CtaSupervision.Web.Pages;

public sealed class IndexModel(IPointCatalog catalog) : PageModel
{
    private static readonly string[] KeyPointIds =
    [
        PointIds.OperatingMode,
        PointIds.SupplyTemperature,
        PointIds.ReturnTemperature,
        PointIds.OutdoorTemperature,
        PointIds.Co2,
        PointIds.HeatRecoveryEfficiency,
        PointIds.RecoveredPower,
        PointIds.SupplyAirflow,
    ];

    /// <summary>Indicateurs affichés en tête du synoptique.</summary>
    public IReadOnlyList<PointDefinition> KeyPoints { get; } =
        KeyPointIds.Select(id => catalog.Find(id)).OfType<PointDefinition>().ToList();
}
