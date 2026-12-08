namespace CtaSupervision.Infrastructure.Modbus;

/// <summary>
/// Un point de la supervision stocké dans un registre de maintien (holding register) 16 bits.
/// Valeur physique = valeur brute / <see cref="Scale"/> (ex. Scale = 10 pour une résolution de 0,1 °C).
/// </summary>
public sealed class ModbusRegisterMapping
{
    public string PointId { get; set; } = string.Empty;

    public ushort Address { get; set; }

    public double Scale { get; set; } = 1;

    /// <summary>Registre signé (complément à deux), pour les valeurs négatives comme une température extérieure.</summary>
    public bool IsSigned { get; set; }

    /// <summary>La supervision peut écrire ce registre (consignes).</summary>
    public bool Writable { get; set; }
}
