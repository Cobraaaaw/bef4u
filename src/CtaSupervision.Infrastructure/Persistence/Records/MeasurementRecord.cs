namespace CtaSupervision.Infrastructure.Persistence.Records;

public sealed class MeasurementRecord
{
    public long Id { get; set; }

    public DateTimeOffset Timestamp { get; set; }

    public required string PointId { get; set; }

    public double Value { get; set; }
}
