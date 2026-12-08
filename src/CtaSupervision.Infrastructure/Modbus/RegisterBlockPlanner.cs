namespace CtaSupervision.Infrastructure.Modbus;

/// <summary>Plage de registres consécutifs lue en une seule requête.</summary>
public readonly record struct RegisterBlock(ushort StartAddress, ushort Count)
{
    public bool Contains(ushort address) => address >= StartAddress && address < StartAddress + Count;
}

/// <summary>
/// Regroupe les registres à lire en blocs contigus pour limiter le nombre de requêtes
/// (une requête Modbus lit au plus 125 registres).
/// </summary>
public static class RegisterBlockPlanner
{
    public const int MaximumRegistersPerRequest = 125;

    /// <param name="addresses">Adresses à lire.</param>
    /// <param name="maximumGap">Nombre de registres inutilisés tolérés à l'intérieur d'un bloc pour éviter une requête de plus.</param>
    public static IReadOnlyList<RegisterBlock> Plan(IEnumerable<ushort> addresses, int maximumGap = 8)
    {
        ArgumentNullException.ThrowIfNull(addresses);

        var blocks = new List<RegisterBlock>();
        int? start = null;
        var end = 0;

        foreach (var address in addresses.Distinct().Order())
        {
            var fitsInCurrent = start is { } blockStart
                                && address - end <= maximumGap + 1
                                && address - blockStart < MaximumRegistersPerRequest;

            if (fitsInCurrent)
            {
                end = address;
                continue;
            }

            if (start is { } previousStart)
            {
                blocks.Add(new RegisterBlock((ushort)previousStart, (ushort)(end - previousStart + 1)));
            }

            start = address;
            end = address;
        }

        if (start is { } lastStart)
        {
            blocks.Add(new RegisterBlock((ushort)lastStart, (ushort)(end - lastStart + 1)));
        }

        return blocks;
    }
}
