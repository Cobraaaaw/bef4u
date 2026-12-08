namespace CtaSupervision.Infrastructure.Simulation.Control;

/// <summary>Commandes des organes de la CTA, en pourcentage (0 à 100).</summary>
public readonly record struct ActuatorOutputs(
    double SupplyFan,
    double ExtractFan,
    double Wheel,
    double HeatingValve,
    double CoolingValve)
{
    public static ActuatorOutputs Stopped => default;
}
