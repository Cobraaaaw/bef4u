namespace CtaSupervision.Application.Models;

/// <summary>Trace d'une modification faite par un utilisateur.</summary>
public sealed record AuditEntry(
    DateTimeOffset Timestamp,
    string User,
    string PointId,
    double? PreviousValue,
    double NewValue);
