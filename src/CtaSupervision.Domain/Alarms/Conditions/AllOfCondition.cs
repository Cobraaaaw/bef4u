using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Domain.Alarms.Conditions;

/// <summary>Active lorsque toutes les conditions qui la composent sont actives.</summary>
public sealed class AllOfCondition(params IAlarmCondition[] conditions) : IAlarmCondition
{
    public bool IsMet(PlantState state) => conditions.All(condition => condition.IsMet(state));
}
