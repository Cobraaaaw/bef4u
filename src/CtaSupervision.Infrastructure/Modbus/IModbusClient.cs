namespace CtaSupervision.Infrastructure.Modbus;

/// <summary>
/// Client Modbus réduit aux fonctions utiles à la supervision. Les erreurs de transport
/// sont signalées par <see cref="IOException"/> ou <see cref="TimeoutException"/>, les
/// refus de l'automate par <see cref="ModbusException"/>.
/// </summary>
public interface IModbusClient
{
    Task<ushort[]> ReadHoldingRegistersAsync(ushort startAddress, ushort count, CancellationToken cancellationToken);

    Task WriteSingleRegisterAsync(ushort address, ushort value, CancellationToken cancellationToken);
}
