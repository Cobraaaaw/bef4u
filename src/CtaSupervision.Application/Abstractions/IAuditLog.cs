using CtaSupervision.Application.Models;

namespace CtaSupervision.Application.Abstractions;

public interface IAuditLog
{
    Task RecordAsync(AuditEntry entry, CancellationToken cancellationToken);

    Task<IReadOnlyList<AuditEntry>> GetRecentAsync(int count, CancellationToken cancellationToken);
}
