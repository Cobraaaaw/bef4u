namespace CtaSupervision.Infrastructure.Simulation.Control;

/// <summary>
/// Système du premier ordre : la valeur rejoint sa cible de façon exponentielle,
/// avec une constante de temps donnée. Modélise l'inertie thermique.
/// </summary>
public sealed class FirstOrderLag(TimeSpan timeConstant, double initialValue)
{
    private readonly double _timeConstantSeconds = timeConstant > TimeSpan.Zero
        ? timeConstant.TotalSeconds
        : throw new ArgumentOutOfRangeException(nameof(timeConstant));

    public double Value { get; private set; } = initialValue;

    public double Update(double target, TimeSpan elapsed)
    {
        var alpha = 1 - Math.Exp(-elapsed.TotalSeconds / _timeConstantSeconds);
        Value += (target - Value) * alpha;
        return Value;
    }
}
