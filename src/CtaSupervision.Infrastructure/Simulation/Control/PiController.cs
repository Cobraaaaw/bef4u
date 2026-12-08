namespace CtaSupervision.Infrastructure.Simulation.Control;

/// <summary>
/// Régulateur proportionnel-intégral avec saturation et anti-emballement de l'intégrale.
/// </summary>
public sealed class PiController
{
    private readonly double _gain;
    private readonly double _integralTimeSeconds;
    private readonly double _min;
    private readonly double _max;
    private readonly double _initialOutput;
    private double _integral;

    /// <param name="gain">Gain proportionnel (unité de sortie par unité d'écart).</param>
    /// <param name="integralTime">Temps d'intégrale : plus il est court, plus l'action intégrale est forte.</param>
    /// <param name="min">Sortie minimale.</param>
    /// <param name="max">Sortie maximale.</param>
    /// <param name="initialOutput">Sortie au démarrage et après réinitialisation.</param>
    public PiController(double gain, TimeSpan integralTime, double min, double max, double initialOutput)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(integralTime, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

        _gain = gain;
        _integralTimeSeconds = integralTime.TotalSeconds;
        _min = min;
        _max = max;
        _initialOutput = Math.Clamp(initialOutput, min, max);
        _integral = _initialOutput;
    }

    /// <param name="error">Écart consigne − mesure (ou l'inverse selon le sens d'action souhaité).</param>
    /// <param name="elapsed">Temps écoulé depuis le dernier appel.</param>
    public double Update(double error, TimeSpan elapsed)
    {
        var proportional = _gain * error;
        _integral = Math.Clamp(_integral + (proportional * elapsed.TotalSeconds / _integralTimeSeconds), _min, _max);
        return Math.Clamp(proportional + _integral, _min, _max);
    }

    public void Reset() => _integral = _initialOutput;
}
