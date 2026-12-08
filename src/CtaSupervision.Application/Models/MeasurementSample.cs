namespace CtaSupervision.Application.Models;

/// <summary>Valeur historisée d'un point.</summary>
public sealed record MeasurementSample(DateTimeOffset Timestamp, string PointId, double Value);
