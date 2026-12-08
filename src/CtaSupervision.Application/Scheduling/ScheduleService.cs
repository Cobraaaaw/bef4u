using CtaSupervision.Application.Abstractions;
using CtaSupervision.Domain.Common;
using CtaSupervision.Domain.Scheduling;

namespace CtaSupervision.Application.Scheduling;

public interface IScheduleService
{
    Task<WeeklySchedule> GetScheduleAsync(CancellationToken cancellationToken);

    Task<ScheduleSettings> GetSettingsAsync(CancellationToken cancellationToken);

    /// <summary>Ajoute une plage (son identifiant est ignoré) après vérification de sa cohérence.</summary>
    Task<OperationResult> AddSlotAsync(ScheduleSlot slot, CancellationToken cancellationToken);

    Task<OperationResult> DeleteSlotAsync(long id, CancellationToken cancellationToken);

    Task<OperationResult> SaveSettingsAsync(ScheduleSettings settings, CancellationToken cancellationToken);
}

/// <summary>Modification du planning par les exploitants.</summary>
public sealed class ScheduleService(IScheduleRepository repository) : IScheduleService
{
    public async Task<WeeklySchedule> GetScheduleAsync(CancellationToken cancellationToken)
    {
        var slots = await repository.GetSlotsAsync(cancellationToken).ConfigureAwait(false);
        var settings = await repository.GetSettingsAsync(cancellationToken).ConfigureAwait(false);
        return new WeeklySchedule(slots, settings.UnoccupiedMode);
    }

    public Task<ScheduleSettings> GetSettingsAsync(CancellationToken cancellationToken) =>
        repository.GetSettingsAsync(cancellationToken);

    public async Task<OperationResult> AddSlotAsync(ScheduleSlot slot, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(slot);

        var candidate = slot with { Id = 0 };
        var schedule = await GetScheduleAsync(cancellationToken).ConfigureAwait(false);

        var validation = schedule.CanAdd(candidate);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        await repository.AddSlotAsync(candidate, cancellationToken).ConfigureAwait(false);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteSlotAsync(long id, CancellationToken cancellationToken) =>
        await repository.DeleteSlotAsync(id, cancellationToken).ConfigureAwait(false)
            ? OperationResult.Success()
            : OperationResult.Failure("Cette plage n'existe pas.");

    public async Task<OperationResult> SaveSettingsAsync(ScheduleSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (!Enum.IsDefined(settings.UnoccupiedMode))
        {
            return OperationResult.Failure("Le mode d'inoccupation choisi n'existe pas.");
        }

        await repository.SaveSettingsAsync(settings, cancellationToken).ConfigureAwait(false);
        return OperationResult.Success();
    }
}
