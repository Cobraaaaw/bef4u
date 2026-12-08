namespace CtaSupervision.Infrastructure.Modbus;

/// <summary>Connexion à l'automate en Modbus TCP (section « Modbus » de la configuration).</summary>
public sealed class ModbusOptions
{
    public const string SectionName = "Modbus";

    public string Host { get; set; } = "127.0.0.1";

    public int Port { get; set; } = 502;

    /// <summary>Identifiant d'esclave (« unit id ») de l'automate.</summary>
    public byte UnitId { get; set; } = 1;

    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary>Table de correspondance entre les points de la supervision et les registres de l'automate.</summary>
    public IList<ModbusRegisterMapping> Registers { get; } = [];
}
