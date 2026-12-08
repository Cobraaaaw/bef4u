using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Alarms;

namespace CtaSupervision.Application.Abstractions;

public interface IAlarmRepository
{
    Task RecordAsync(IReadOnlyCollection<AlarmTransition> transitions, CancellationToken cancellationToken);

    /// <summary>Clôt les alarmes restées ouvertes (ex. au redémarrage de la supervision).</summary>
    Task CloseAllActiveAsync(DateTimeOffset closedAt, CancellationToken cancellationToken);

    Task<bool> AcknowledgeAsync(long alarmId, string user, DateTimeOffset acknowledgedAt, CancellationToken cancellationToken);

    Task<IReadOnlyList<AlarmEvent>> GetActiveAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<AlarmEvent>> GetHistoryAsync(int count, CancellationToken cancellationToken);
}
