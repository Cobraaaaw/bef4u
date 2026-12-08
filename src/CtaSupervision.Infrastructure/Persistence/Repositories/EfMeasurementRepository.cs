using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;

namespace CtaSupervision.Infrastructure.Persistence.Repositories;

internal sealed class EfMeasurementRepository(SupervisionDbContext context) : IMeasurementRepository
{
    public async Task AddRangeAsync(IReadOnlyCollection<MeasurementSample> samples, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(samples);

        context.Measurements.AddRange(samples.Select(sample => new MeasurementRecord
        {
            Timestamp = sample.Timestamp,
            PointId = sample.PointId,
            Value = sample.Value,
        }));

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<MeasurementSample>> GetSeriesAsync(
        string pointId,
        DateTimeOffset since,
        DateTimeOffset until,
        CancellationToken cancellationToken) =>
        await context.Measurements
            .AsNoTracking()
            .Where(record => record.PointId == pointId && record.Timestamp >= since && record.Timestamp <= until)
            .OrderBy(record => record.Timestamp)
            .Select(record => new MeasurementSample(record.Timestamp, record.PointId, record.Value))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    public Task<int> DeleteOlderThanAsync(DateTimeOffset cutoff, CancellationToken cancellationToken) =>
        context.Measurements
            .Where(record => record.Timestamp < cutoff)
            .ExecuteDeleteAsync(cancellationToken);
}
