using CtaSupervision.Application.Models;

namespace CtaSupervision.Application.Abstractions;

public interface IMeasurementRepository
{
    Task AddRangeAsync(IReadOnlyCollection<MeasurementSample> samples, CancellationToken cancellationToken);

    Task<IReadOnlyList<MeasurementSample>> GetSeriesAsync(
        string pointId,
        DateTimeOffset since,
        DateTimeOffset until,
        CancellationToken cancellationToken);

    /// <summary>Supprime les mesures antérieures à la date donnée et retourne leur nombre.</summary>
    Task<int> DeleteOlderThanAsync(DateTimeOffset cutoff, CancellationToken cancellationToken);
}
