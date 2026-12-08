namespace CtaSupervision.Infrastructure.Modbus;

/// <summary>Réponse d'exception renvoyée par l'automate, ou trame Modbus invalide.</summary>
public sealed class ModbusException : Exception
{
    public ModbusException()
    {
    }

    public ModbusException(string message)
        : base(message)
    {
    }

    public ModbusException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public static ModbusException FromExceptionCode(byte code) => new(code switch
    {
        1 => "Fonction non supportée par l'automate (code 1).",
        2 => "Adresse de registre invalide (code 2).",
        3 => "Valeur refusée par l'automate (code 3).",
        4 => "Défaut de l'automate (code 4).",
        6 => "Automate occupé (code 6).",
        _ => $"Exception Modbus (code {code}).",
    });
}
