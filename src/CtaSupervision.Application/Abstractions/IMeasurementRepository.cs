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
}
