using CtaSupervision.Domain.Points;

namespace CtaSupervision.Infrastructure.Persistence.Records;

public sealed class ScheduleSlotRecord
{
    public long Id { get; set; }

    public DayOfWeek Day { get; set; }

    public TimeOnly Start { get; set; }

    public TimeOnly End { get; set; }

    public OperatingMode Mode { get; set; }
}
