using CtaSupervision.Domain.Common;
using CtaSupervision.Infrastructure.Simulation;
using Microsoft.AspNetCore.Mvc;

namespace CtaSupervision.Web.Pages;

/// <summary>Commandes du simulateur. Page indisponible lorsqu'un automate réel est branché.</summary>
public sealed class SimulationModel(IEnumerable<ISimulationControl> simulationControls) : SupervisionPageModel
{
    public sealed record FaultView(SimulationFaults Fault, string Label, string Effect, bool IsActive);

    private static readonly IReadOnlyList<(SimulationFaults Fault, string Label, string Effect)> FaultCatalog =
    [
        (SimulationFaults.SupplyFilterClogging, "Encrassement du filtre de soufflage", "La perte de charge monte jusqu'à l'alarme « filtre encrassé »."),
        (SimulationFaults.WheelBeltBroken, "Courroie de roue cassée", "La roue ne récupère plus rien : alarme de rendement, la batterie chaude compense."),
        (SimulationFaults.SupplyFanFailure, "Panne du ventilateur de soufflage", "Plus de débit d'air soufflé : alarme critique."),
        (SimulationFaults.FireAlarm, "Alarme incendie", "La CTA s'arrête immédiatement."),
    ];

    private readonly ISimulationControl? _simulation = simulationControls.FirstOrDefault();

    public IReadOnlyList<FaultView> Faults { get; private set; } = [];

    public double? OutdoorTemperatureOverride { get; private set; }

    public IActionResult OnGet()
    {
        if (_simulation is null)
        {
            return NotFound();
        }

        OutdoorTemperatureOverride = _simulation.OutdoorTemperatureOverride;
        Faults = FaultCatalog
            .Select(entry => new FaultView(entry.Fault, entry.Label, entry.Effect, _simulation.ActiveFaults.HasFlag(entry.Fault)))
            .ToList();
        return Page();
    }

    public IActionResult OnPostFault(SimulationFaults fault, bool active) =>
        Apply(simulation => simulation.SetFault(fault, active), active ? "Panne déclenchée." : "Panne supprimée.");

    public IActionResult OnPostOutdoor(double? temperature) =>
        Apply(simulation => simulation.OutdoorTemperatureOverride = temperature,
            temperature is null ? "Retour au profil météo journalier." : "Température extérieure imposée.");

    private IActionResult Apply(Action<ISimulationControl> action, string successMessage)
    {
        if (_simulation is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return RedirectWithStatus(OperationResult.Failure("Valeur invalide."), string.Empty);
        }

        action(_simulation);
        return RedirectWithStatus(OperationResult.Success(), successMessage);
    }
}
