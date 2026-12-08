namespace CtaSupervision.Infrastructure.Simulation;

/// <summary>Commandes réservées au simulateur : météo forcée et injection de pannes.</summary>
public interface ISimulationControl
{
    /// <summary>Température extérieure imposée, ou <c>null</c> pour le profil journalier.</summary>
    double? OutdoorTemperatureOverride { get; set; }

    SimulationFaults ActiveFaults { get; }

    void SetFault(SimulationFaults fault, bool active);
}
