using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Application.Setpoints;
using CtaSupervision.Domain.Common;
using CtaSupervision.Domain.Points;
using CtaSupervision.Web.Formatting;
using Microsoft.AspNetCore.Mvc;

namespace CtaSupervision.Web.Pages;

public sealed class CommandsModel(
    IPointCatalog catalog,
    ISetpointService setpointService,
    IPlantSnapshotStore store,
    PointValueFormatter formatter) : SupervisionPageModel
{
    private const int RecentChangesCount = 15;

    public sealed record SetpointView(PointDefinition Point, double? CurrentValue);

    public IReadOnlyList<SetpointView> Setpoints { get; private set; } = [];

    public IReadOnlyList<AuditEntry> RecentChanges { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var state = store.Current.State;
        Setpoints = catalog.All
            .Where(point => point.IsWritable)
            .Select(point => new SetpointView(point, state.Get(point.Id)))
            .ToList();

        RecentChanges = await setpointService.GetRecentChangesAsync(RecentChangesCount, cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(string pointId, double value, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return RedirectWithStatus(OperationResult.Failure("La valeur saisie n'est pas un nombre valide."), string.Empty);
        }

        var result = await setpointService.ChangeAsync(pointId, value, cancellationToken);
        return RedirectWithStatus(result, $"« {LabelOf(pointId)} » réglé sur {formatter.Format(pointId, value)}.");
    }

    public string LabelOf(string pointId) => catalog.Find(pointId)?.Label ?? pointId;

    public string Format(string pointId, double? value) => formatter.Format(pointId, value);

    /// <summary>Pas de saisie cohérent avec le nombre de décimales affichées.</summary>
    public static string StepOf(PointDefinition point)
    {
        ArgumentNullException.ThrowIfNull(point);
        return point.Decimals == 0 ? "1" : (1 / Math.Pow(10, point.Decimals)).ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
