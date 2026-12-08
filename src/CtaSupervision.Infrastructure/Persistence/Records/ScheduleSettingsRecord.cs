using CtaSupervision.Domain.Points;

namespace CtaSupervision.Infrastructure.Persistence.Records;

/// <summary>Ligne unique de réglages du planning.</summary>
public sealed class ScheduleSettingsRecord
{
    public const int SingletonId = 1;

    public int Id { get; set; } = SingletonId;

    public bool IsEnabled { get; set; }

    public OperatingMode UnoccupiedMode { get; set; }
}
