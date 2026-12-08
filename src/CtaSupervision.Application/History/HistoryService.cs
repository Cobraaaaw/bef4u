using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Points;

namespace CtaSupervision.Application.History;

public interface IHistoryService
{
    /// <summary>Série d'un point sur la période écoulée, ou <c>null</c> si le point est inconnu.</summary>
    Task<IReadOnlyList<MeasurementSample>?> GetRecentSeriesAsync(
        string pointId,
        TimeSpan period,
        CancellationToken cancellationToken);
}

public sealed class HistoryService(
    IPointCatalog catalog,
    IMeasurementRepository repository,
    TimeProvider timeProvider) : IHistoryService
{
    public static readonly TimeSpan MaximumPeriod = TimeSpan.FromDays(7);

    public async Task<IReadOnlyList<MeasurementSample>?> GetRecentSeriesAsync(
        string pointId,
        TimeSpan period,
        CancellationToken cancellationToken)
    {
        if (catalog.Find(pointId) is null)
        {
            return null;
        }

        var boundedPeriod = period <= TimeSpan.Zero || period > MaximumPeriod ? MaximumPeriod : period;
        var now = timeProvider.GetUtcNow();

        return await repository
            .GetSeriesAsync(pointId, now - boundedPeriod, now, cancellationToken)
            .ConfigureAwait(false);
    }
}
