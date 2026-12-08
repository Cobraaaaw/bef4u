namespace CtaSupervision.Infrastructure.Persistence.Records;

public sealed class AuditRecord
{
    public long Id { get; set; }

    public DateTimeOffset Timestamp { get; set; }

    public required string User { get; set; }

    public required string PointId { get; set; }

    public double? PreviousValue { get; set; }

    public double NewValue { get; set; }
}
