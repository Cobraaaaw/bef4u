using CtaSupervision.Domain.Alarms.Conditions;

namespace CtaSupervision.Domain.Alarms;

/// <summary>
/// Définition d'une alarme : sa condition et la temporisation pendant laquelle
/// la condition doit rester vraie avant le déclenchement (anti-rebond).
/// </summary>
public sealed record AlarmDefinition(
    string Code,
    string Label,
    AlarmSeverity Severity,
    IAlarmCondition Condition,
    TimeSpan Delay);
