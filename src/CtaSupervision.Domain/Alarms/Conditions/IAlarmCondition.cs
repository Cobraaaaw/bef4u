using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Domain.Alarms.Conditions;

/// <summary>
/// Condition de déclenchement d'une alarme. Une condition dont les points
/// requis sont absents de l'état est considérée comme inactive.
/// </summary>
public interface IAlarmCondition
{
    bool IsMet(PlantState state);
}
