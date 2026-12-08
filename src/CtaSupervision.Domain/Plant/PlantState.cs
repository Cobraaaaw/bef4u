namespace CtaSupervision.Domain.Plant;

/// <summary>
/// Photographie immuable des valeurs de la CTA à un instant donné.
/// </summary>
public sealed record PlantState
{
    public PlantState(DateTimeOffset timestamp, IReadOnlyDictionary<string, double> values, bool isCommunicationOk)
    {
        ArgumentNullException.ThrowIfNull(values);

        Timestamp = timestamp;
        Values = values;
        IsCommunicationOk = isCommunicationOk;
    }

    /// <summary>État initial, avant la première lecture de l'automate.</summary>
    public static PlantState Unknown { get; } =
        new(DateTimeOffset.MinValue, new Dictionary<string, double>(), isCommunicationOk: false);

    public DateTimeOffset Timestamp { get; }

    public IReadOnlyDictionary<string, double> Values { get; }

    /// <summary>Faux lorsque la dernière lecture a échoué : les valeurs sont alors périmées.</summary>
    public bool IsCommunicationOk { get; }

    public double? Get(string pointId) => Values.TryGetValue(pointId, out var value) ? value : null;

    /// <summary>Retourne une copie enrichie de valeurs supplémentaires (ex. valeurs calculées).</summary>
    public PlantState With(IReadOnlyDictionary<string, double> additionalValues)
    {
        ArgumentNullException.ThrowIfNull(additionalValues);

        var merged = new Dictionary<string, double>(Values, StringComparer.Ordinal);
        foreach (var (pointId, value) in additionalValues)
        {
            merged[pointId] = value;
        }

        return new PlantState(Timestamp, merged, IsCommunicationOk);
    }

    /// <summary>Marque l'état comme périmé suite à une perte de communication.</summary>
    public PlantState AsStale() => new(Timestamp, Values, isCommunicationOk: false);
}
