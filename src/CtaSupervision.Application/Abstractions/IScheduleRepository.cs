using CtaSupervision.Domain.Scheduling;

namespace CtaSupervision.Application.Abstractions;

public interface IScheduleRepository
{
    Task<IReadOnlyList<ScheduleSlot>> GetSlotsAsync(CancellationToken cancellationToken);

    Task AddSlotAsync(ScheduleSlot slot, CancellationToken cancellationToken);

    Task<bool> DeleteSlotAsync(long id, CancellationToken cancellationToken);

    Task<ScheduleSettings> GetSettingsAsync(CancellationToken cancellationToken);

    Task SaveSettingsAsync(ScheduleSettings settings, CancellationToken cancellationToken);
}
