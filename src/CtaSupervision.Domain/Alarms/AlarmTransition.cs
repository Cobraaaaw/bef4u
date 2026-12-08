namespace CtaSupervision.Domain.Alarms;

public enum AlarmTransitionKind
{
    Raised,
    Cleared,
}

/// <summary>Apparition ou disparition d'une alarme à un instant donné.</summary>
public sealed record AlarmTransition(AlarmDefinition Alarm, AlarmTransitionKind Kind, DateTimeOffset OccurredAt);
