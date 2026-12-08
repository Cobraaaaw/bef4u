using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Monitoring;

namespace CtaSupervision.Application.History;

public interface IHistoryRetentionService
{
    /// <summary>Supprime les mesures plus anciennes que la durée de rétention. Retourne le nombre supprimé.</summary>
    Task<int> PurgeExpiredAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Limite la taille de l'historique des mesures. Les alarmes et le journal
/// d'audit ne sont pas purgés : ils ont valeur de traçabilité.
/// </summary>
public sealed class HistoryRetentionService(
    IMeasurementRepository repository,
    MonitoringOptions options,
    TimeProvider timeProvider) : IHistoryRetentionService
{
    public Task<int> PurgeExpiredAsync(CancellationToken cancellationToken) =>
        repository.DeleteOlderThanAsync(timeProvider.GetUtcNow() - options.HistoryRetention, cancellationToken);
}
