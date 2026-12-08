using CtaSupervision.Application.History;
using CtaSupervision.Web.Formatting;

namespace CtaSupervision.Web.Endpoints;

public static class HistoryEndpoints
{
    private const int DefaultMinutes = 60;

    public sealed record HistoryPointDto(string Time, double Value);

    /// <summary>GET /api/history/{pointId}?minutes=60 : série d'un point pour les courbes.</summary>
    public static IEndpointRouteBuilder MapHistoryApi(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/history/{pointId}", GetSeriesAsync);
        return endpoints;
    }

    private static async Task<IResult> GetSeriesAsync(
        string pointId,
        int? minutes,
        IHistoryService historyService,
        CancellationToken cancellationToken)
    {
        var period = TimeSpan.FromMinutes(minutes ?? DefaultMinutes);
        var series = await historyService.GetRecentSeriesAsync(pointId, period, cancellationToken).ConfigureAwait(false);

        return series is null
            ? Results.NotFound()
            : Results.Ok(series.Select(sample => new HistoryPointDto(
                PointValueFormatter.FormatTimestamp(sample.Timestamp),
                sample.Value)));
    }
}
