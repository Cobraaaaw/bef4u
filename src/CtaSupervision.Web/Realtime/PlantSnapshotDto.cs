namespace CtaSupervision.Web.Realtime;

/// <summary>État diffusé aux navigateurs : valeurs brutes (animations) et valeurs formatées (affichage).</summary>
public sealed record PlantSnapshotDto(
    string Timestamp,
    bool CommunicationOk,
    IReadOnlyDictionary<string, double> Values,
    IReadOnlyDictionary<string, string> Display,
    IReadOnlyList<AlarmDto> Alarms);

public sealed record AlarmDto(
    long Id,
    string Label,
    string Severity,
    string SeverityClass,
    string RaisedAt,
    bool Acknowledged);
