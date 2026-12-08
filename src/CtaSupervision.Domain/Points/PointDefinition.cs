using System.Globalization;
using CtaSupervision.Domain.Common;

namespace CtaSupervision.Domain.Points;

/// <summary>
/// Fiche descriptive d'un point de données : identité, unité, nature et règles d'écriture.
/// </summary>
public sealed record PointDefinition
{
    public PointDefinition(
        string id,
        string label,
        string unit,
        PointKind kind,
        int decimals = 1,
        ValueRange? range = null,
        IReadOnlyDictionary<int, string>? options = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        ArgumentOutOfRangeException.ThrowIfNegative(decimals);

        Id = id;
        Label = label;
        Unit = unit;
        Kind = kind;
        Decimals = decimals;
        Range = range;
        Options = options ?? new Dictionary<int, string>();
    }

    public string Id { get; }

    public string Label { get; }

    public string Unit { get; }

    public PointKind Kind { get; }

    public int Decimals { get; }

    public ValueRange? Range { get; }

    /// <summary>Libellés des valeurs discrètes (ex. modes de fonctionnement). Vide pour une valeur continue.</summary>
    public IReadOnlyDictionary<int, string> Options { get; }

    public bool IsWritable => Kind == PointKind.Setpoint;

    public bool IsEnumerated => Options.Count > 0;

    /// <summary>Vérifie qu'une valeur peut être écrite sur ce point.</summary>
    public OperationResult ValidateWrite(double value)
    {
        if (!IsWritable)
        {
            return OperationResult.Failure($"Le point « {Label} » est en lecture seule.");
        }

        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return OperationResult.Failure($"La valeur de « {Label} » n'est pas un nombre valide.");
        }

        if (IsEnumerated && !IsKnownOption(value))
        {
            return OperationResult.Failure($"La valeur {Format(value)} n'est pas une option valide pour « {Label} ».");
        }

        if (Range is { } range && !range.Contains(value))
        {
            return OperationResult.Failure(
                $"La valeur {Format(value)} {Unit} de « {Label} » doit être comprise entre {Format(range.Min)} et {Format(range.Max)} {Unit}.");
        }

        return OperationResult.Success();
    }

    private bool IsKnownOption(double value) =>
        value == Math.Floor(value) && Options.ContainsKey((int)value);

    private string Format(double value) =>
        value.ToString($"F{Decimals}", CultureInfo.GetCultureInfo("fr-BE"));
}
