using System.Linq.Expressions;
using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Alarms;
using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;

namespace CtaSupervision.Infrastructure.Persistence.Repositories;

internal sealed class EfAlarmRepository(SupervisionDbContext context) : IAlarmRepository
{
    private static readonly Expression<Func<AlarmRecord, AlarmEvent>> ToModel = record => new AlarmEvent(
        record.Id,
        record.Code,
        record.Label,
        record.Severity,
        record.RaisedAt,
        record.ClearedAt,
        record.AcknowledgedAt,
        record.AcknowledgedBy);

    private IQueryable<AlarmRecord> OpenAlarms => context.Alarms.Where(record => record.ClearedAt == null);

    public async Task RecordAsync(IReadOnlyCollection<AlarmTransition> transitions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transitions);

        foreach (var transition in transitions)
        {
            if (transition.Kind == AlarmTransitionKind.Raised)
            {
                context.Alarms.Add(new AlarmRecord
                {
                    Code = transition.Alarm.Code,
                    Label = transition.Alarm.Label,
                    Severity = transition.Alarm.Severity,
                    RaisedAt = transition.OccurredAt,
                });
            }
            else
            {
                await CloseAsync(transition.Alarm.Code, transition.OccurredAt, cancellationToken).ConfigureAwait(false);
            }
        }

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task CloseAllActiveAsync(DateTimeOffset closedAt, CancellationToken cancellationToken)
    {
        await OpenAlarms
            .ExecuteUpdateAsync(setters => setters.SetProperty(record => record.ClearedAt, closedAt), cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> AcknowledgeAsync(
        long alarmId,
        string user,
        DateTimeOffset acknowledgedAt,
        CancellationToken cancellationToken)
    {
        var updated = await context.Alarms
            .Where(record => record.Id == alarmId && record.AcknowledgedAt == null)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(record => record.AcknowledgedAt, acknowledgedAt)
                    .SetProperty(record => record.AcknowledgedBy, user),
                cancellationToken)
            .ConfigureAwait(false);

        return updated > 0;
    }

    public async Task<IReadOnlyList<AlarmEvent>> GetActiveAsync(CancellationToken cancellationToken) =>
        await OpenAlarms
            .AsNoTracking()
            .OrderByDescending(record => record.RaisedAt)
            .Select(ToModel)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    public async Task<IReadOnlyList<AlarmEvent>> GetHistoryAsync(int count, CancellationToken cancellationToken) =>
        await context.Alarms
            .AsNoTracking()
            .OrderByDescending(record => record.RaisedAt)
            .Take(count)
            .Select(ToModel)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    private async Task CloseAsync(string code, DateTimeOffset clearedAt, CancellationToken cancellationToken)
    {
        var open = await OpenAlarms
            .Where(record => record.Code == code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var record in open)
        {
            record.ClearedAt = clearedAt;
        }
    }
}
