using CtaSupervision.Application.Abstractions;
using CtaSupervision.Domain.Scheduling;
using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;

namespace CtaSupervision.Infrastructure.Persistence.Repositories;

internal sealed class EfScheduleRepository(SupervisionDbContext context) : IScheduleRepository
{
    public async Task<IReadOnlyList<ScheduleSlot>> GetSlotsAsync(CancellationToken cancellationToken)
    {
        var records = await context.ScheduleSlots
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        // Tri en mémoire : l'ordre des jours (lundi d'abord) n'est pas celui de l'énumération.
        return records
            .Select(record => new ScheduleSlot(record.Id, record.Day, record.Start, record.End, record.Mode))
            .OrderBy(slot => WeekDays.OrderOf(slot.Day))
            .ThenBy(slot => slot.Start)
            .ToList();
    }

    public async Task AddSlotAsync(ScheduleSlot slot, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(slot);

        context.ScheduleSlots.Add(new ScheduleSlotRecord
        {
            Day = slot.Day,
            Start = slot.Start,
            End = slot.End,
            Mode = slot.Mode,
        });

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<bool> DeleteSlotAsync(long id, CancellationToken cancellationToken) =>
        await context.ScheduleSlots
            .Where(record => record.Id == id)
            .ExecuteDeleteAsync(cancellationToken)
            .ConfigureAwait(false) > 0;

    public async Task<ScheduleSettings> GetSettingsAsync(CancellationToken cancellationToken)
    {
        var record = await context.ScheduleSettings
            .AsNoTracking()
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        return record is null ? ScheduleSettings.Default : new ScheduleSettings(record.IsEnabled, record.UnoccupiedMode);
    }

    public async Task SaveSettingsAsync(ScheduleSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var record = await context.ScheduleSettings
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (record is null)
        {
            record = new ScheduleSettingsRecord();
            context.ScheduleSettings.Add(record);
        }

        record.IsEnabled = settings.IsEnabled;
        record.UnoccupiedMode = settings.UnoccupiedMode;
        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
