using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;

namespace CtaSupervision.Infrastructure.Persistence.Repositories;

internal sealed class EfAuditLog(SupervisionDbContext context) : IAuditLog
{
    public async Task RecordAsync(AuditEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);

        context.AuditLog.Add(new AuditRecord
        {
            Timestamp = entry.Timestamp,
            User = entry.User,
            PointId = entry.PointId,
            PreviousValue = entry.PreviousValue,
            NewValue = entry.NewValue,
        });

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<AuditEntry>> GetRecentAsync(int count, CancellationToken cancellationToken) =>
        await context.AuditLog
            .AsNoTracking()
            .OrderByDescending(record => record.Timestamp)
            .Take(count)
            .Select(record => new AuditEntry(record.Timestamp, record.User, record.PointId, record.PreviousValue, record.NewValue))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}
