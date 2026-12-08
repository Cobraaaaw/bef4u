using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Common;
using CtaSupervision.Domain.Points;

namespace CtaSupervision.Application.Setpoints;

public interface ISetpointService
{
    Task<OperationResult> ChangeAsync(string pointId, double value, CancellationToken cancellationToken);

    Task<IReadOnlyList<AuditEntry>> GetRecentChangesAsync(int count, CancellationToken cancellationToken);
}

/// <summary>
/// Modification des consignes : validation côté serveur (bornes, options),
/// écriture dans l'automate puis traçabilité de l'action.
/// </summary>
public sealed class SetpointService(
    IPointCatalog catalog,
    IPlantDriver driver,
    IPlantSnapshotStore store,
    IAuditLog auditLog,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : ISetpointService
{
    public async Task<OperationResult> ChangeAsync(string pointId, double value, CancellationToken cancellationToken)
    {
        if (catalog.Find(pointId) is not { } point)
        {
            return OperationResult.Failure($"Le point « {pointId} » est inconnu.");
        }

        var validation = point.ValidateWrite(value);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        var previousValue = store.Current.State.Get(pointId);

        try
        {
            await driver.WriteAsync(pointId, value, cancellationToken).ConfigureAwait(false);
        }
        catch (PlantCommunicationException exception)
        {
            return OperationResult.Failure($"L'automate n'a pas pris en compte « {point.Label} » : {exception.Message}");
        }

        var entry = new AuditEntry(timeProvider.GetUtcNow(), currentUser.Name, pointId, previousValue, value);
        await auditLog.RecordAsync(entry, cancellationToken).ConfigureAwait(false);

        return OperationResult.Success();
    }

    public Task<IReadOnlyList<AuditEntry>> GetRecentChangesAsync(int count, CancellationToken cancellationToken) =>
        auditLog.GetRecentAsync(count, cancellationToken);
}
