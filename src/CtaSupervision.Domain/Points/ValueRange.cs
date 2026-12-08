using System.Globalization;

namespace CtaSupervision.Domain.Points;

/// <summary>Plage de valeurs admissibles, bornes incluses.</summary>
public readonly record struct ValueRange
{
    public ValueRange(double min, double max)
    {
        if (min > max)
        {
            throw new ArgumentException($"La borne minimale ({min}) dépasse la borne maximale ({max}).", nameof(min));
        }

        Min = min;
        Max = max;
    }

    public double Min { get; }

    public double Max { get; }

    public bool Contains(double value) => value >= Min && value <= Max;

    public override string ToString() =>
        string.Create(CultureInfo.InvariantCulture, $"[{Min} ; {Max}]");
}
