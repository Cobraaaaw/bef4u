using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Tests.TestDoubles;

/// <summary>Construit des états de CTA lisibles dans les tests.</summary>
internal sealed class PlantStateBuilder
{
    public static readonly DateTimeOffset DefaultTime = new(2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

    private readonly Dictionary<string, double> _values = new(StringComparer.Ordinal);
    private DateTimeOffset _timestamp = DefaultTime;
    private bool _communicationOk = true;

    public PlantStateBuilder With(string pointId, double value)
    {
        _values[pointId] = value;
        return this;
    }

    public PlantStateBuilder At(DateTimeOffset timestamp)
    {
        _timestamp = timestamp;
        return this;
    }

    public PlantStateBuilder WithoutCommunication()
    {
        _communicationOk = false;
        return this;
    }

    public PlantState Build() => new(_timestamp, new Dictionary<string, double>(_values), _communicationOk);
}
