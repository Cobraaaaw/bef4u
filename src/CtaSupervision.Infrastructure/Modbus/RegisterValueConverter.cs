namespace CtaSupervision.Infrastructure.Modbus;

/// <summary>Conversion entre valeur brute d'un registre 16 bits et valeur physique.</summary>
public static class RegisterValueConverter
{
    public static double ToValue(ushort raw, ModbusRegisterMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(mapping);

        double integer = mapping.IsSigned ? unchecked((short)raw) : raw;
        return integer / mapping.Scale;
    }

    /// <exception cref="ArgumentOutOfRangeException">La valeur ne tient pas dans le registre.</exception>
    public static ushort ToRaw(double value, ModbusRegisterMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(mapping);

        var scaled = Math.Round(value * mapping.Scale, MidpointRounding.AwayFromZero);
        double min = mapping.IsSigned ? short.MinValue : ushort.MinValue;
        double max = mapping.IsSigned ? short.MaxValue : ushort.MaxValue;

        if (scaled < min || scaled > max)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value,
                $"La valeur ne tient pas dans le registre {mapping.Address} (plage brute {min} à {max}).");
        }

        return mapping.IsSigned ? unchecked((ushort)(short)scaled) : (ushort)scaled;
    }
}
