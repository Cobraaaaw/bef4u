using CtaSupervision.Domain.Alarms;

namespace CtaSupervision.Application.Models;

/// <summary>Occurrence d'une alarme, de son apparition à sa disparition.</summary>
public sealed record AlarmEvent(
    long Id,
    string Code,
    string Label,
    AlarmSeverity Severity,
    DateTimeOffset RaisedAt,
    DateTimeOffset? ClearedAt,
    DateTimeOffset? AcknowledgedAt,
    string? AcknowledgedBy)
{
    public bool IsActive => ClearedAt is null;

    public bool IsAcknowledged => AcknowledgedAt is not null;
}
