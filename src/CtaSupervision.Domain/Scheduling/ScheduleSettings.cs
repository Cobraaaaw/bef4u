using CtaSupervision.Domain.Points;

namespace CtaSupervision.Domain.Scheduling;

/// <summary>Réglages généraux du planning.</summary>
public sealed record ScheduleSettings(bool IsEnabled, OperatingMode UnoccupiedMode)
{
    public static ScheduleSettings Default { get; } = new(IsEnabled: false, OperatingMode.Economy);
}
