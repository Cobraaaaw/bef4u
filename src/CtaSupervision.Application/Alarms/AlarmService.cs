using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Common;

namespace CtaSupervision.Application.Alarms;

public interface IAlarmService
{
    Task<OperationResult> AcknowledgeAsync(long alarmId, CancellationToken cancellationToken);

    Task<IReadOnlyList<AlarmEvent>> GetHistoryAsync(int count, CancellationToken cancellationToken);

    /// <summary>Clôt les alarmes ouvertes lors d'une session précédente de la supervision.</summary>
    Task CloseOrphanedAlarmsAsync(CancellationToken cancellationToken);
}

/// <summary>Actions des utilisateurs sur les alarmes.</summary>
public sealed class AlarmService(
    IAlarmRepository repository,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IAlarmService
{
    public async Task<OperationResult> AcknowledgeAsync(long alarmId, CancellationToken cancellationToken)
    {
        var acknowledged = await repository
            .AcknowledgeAsync(alarmId, currentUser.Name, timeProvider.GetUtcNow(), cancellationToken)
            .ConfigureAwait(false);

        return acknowledged
            ? OperationResult.Success()
            : OperationResult.Failure("Cette alarme n'existe pas ou a déjà été acquittée.");
    }

    public Task<IReadOnlyList<AlarmEvent>> GetHistoryAsync(int count, CancellationToken cancellationToken) =>
        repository.GetHistoryAsync(count, cancellationToken);

    public Task CloseOrphanedAlarmsAsync(CancellationToken cancellationToken) =>
        repository.CloseAllActiveAsync(timeProvider.GetUtcNow(), cancellationToken);
}
