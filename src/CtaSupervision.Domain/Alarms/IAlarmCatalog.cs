namespace CtaSupervision.Domain.Alarms;

public interface IAlarmCatalog
{
    IReadOnlyList<AlarmDefinition> All { get; }

    AlarmDefinition? Find(string code);
}
