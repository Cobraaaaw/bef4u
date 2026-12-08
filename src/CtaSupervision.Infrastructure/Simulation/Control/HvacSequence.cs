namespace CtaSupervision.Infrastructure.Simulation.Control;

/// <summary>Répartition d'une demande entre la roue et une batterie.</summary>
public readonly record struct SequenceOutputs(double Wheel, double HeatingValve, double CoolingValve);

/// <summary>
/// Séquence de régulation : la demande (−100 = froid maximal, +100 = chaud maximal)
/// sollicite d'abord la roue, gratuite, puis la batterie. Chaud et froid ne sont
/// jamais actifs simultanément.
/// </summary>
public static class HvacSequence
{
    /// <summary>Part de la demande attribuée à la roue lorsque la récupération est utile.</summary>
    private const double WheelShare = 50;

    public static SequenceOutputs Resolve(double demand, double outdoorTemperature, double returnTemperature)
    {
        var clampedDemand = Math.Clamp(demand, -100, 100);

        if (clampedDemand >= 0)
        {
            // Récupérer de la chaleur n'a de sens que si l'air repris est plus chaud que l'air neuf.
            var (wheel, heating) = Split(clampedDemand, recoveryIsUseful: returnTemperature > outdoorTemperature);
            return new SequenceOutputs(wheel, heating, CoolingValve: 0);
        }

        // Air neuf plus frais que l'air repris : roue arrêtée pour profiter du free cooling.
        var (coolWheel, cooling) = Split(-clampedDemand, recoveryIsUseful: outdoorTemperature > returnTemperature);
        return new SequenceOutputs(coolWheel, HeatingValve: 0, cooling);
    }

    private static (double Wheel, double Coil) Split(double demand, bool recoveryIsUseful)
    {
        var wheelShare = recoveryIsUseful ? WheelShare : 0;
        var wheel = wheelShare > 0 ? Percent(demand / wheelShare) : 0;
        var coil = Percent((demand - wheelShare) / (100 - wheelShare));
        return (wheel, coil);
    }

    private static double Percent(double ratio) => Math.Clamp(ratio * 100, 0, 100);
}
