using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Application.Models;

/// <summary>Ce que l'interface affiche : l'état de la CTA et les alarmes en cours.</summary>
public sealed record PlantSnapshot(PlantState State, IReadOnlyList<AlarmEvent> ActiveAlarms)
{
    public static PlantSnapshot Empty { get; } = new(PlantState.Unknown, []);
}
