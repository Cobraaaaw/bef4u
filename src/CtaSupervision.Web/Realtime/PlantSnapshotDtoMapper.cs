using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Points;
using CtaSupervision.Web.Formatting;

namespace CtaSupervision.Web.Realtime;

public sealed class PlantSnapshotDtoMapper(IPointCatalog catalog, PointValueFormatter formatter)
{
    public PlantSnapshotDto ToDto(PlantSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var state = snapshot.State;
        var display = catalog.All.ToDictionary(
            point => point.Id,
            point => formatter.Format(point.Id, state.Get(point.Id)),
            StringComparer.Ordinal);

        var alarms = snapshot.ActiveAlarms
            .Select(alarm => new AlarmDto(
                alarm.Id,
                alarm.Label,
                alarm.Severity.ToLabel(),
                alarm.Severity.ToBadgeClass(),
                PointValueFormatter.FormatTimestamp(alarm.RaisedAt),
                alarm.IsAcknowledged))
            .ToList();

        var timestamp = state.Timestamp == DateTimeOffset.MinValue
            ? PointValueFormatter.MissingValue
            : PointValueFormatter.FormatTimestamp(state.Timestamp);

        return new PlantSnapshotDto(timestamp, state.IsCommunicationOk, state.Values, display, alarms);
    }
}
