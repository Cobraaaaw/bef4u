using CtaSupervision.Domain.Alarms;

namespace CtaSupervision.Infrastructure.Persistence.Records;

public sealed class AlarmRecord
{
    public long Id { get; set; }

    public required string Code { get; set; }

    public required string Label { get; set; }

    public AlarmSeverity Severity { get; set; }

    public DateTimeOffset RaisedAt { get; set; }

    public DateTimeOffset? ClearedAt { get; set; }

    public DateTimeOffset? AcknowledgedAt { get; set; }

    public string? AcknowledgedBy { get; set; }
}
