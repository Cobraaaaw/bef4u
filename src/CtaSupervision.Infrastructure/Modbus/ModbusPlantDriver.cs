using System.Net.Sockets;
using CtaSupervision.Application.Abstractions;

namespace CtaSupervision.Infrastructure.Modbus;

/// <summary>
/// Pilote d'automate réel en Modbus TCP : lit les registres de la table de correspondance
/// par blocs contigus et écrit les consignes registre par registre.
/// </summary>
public sealed class ModbusPlantDriver : IPlantDriver
{
    private readonly IModbusClient _client;
    private readonly IReadOnlyList<ModbusRegisterMapping> _mappings;
    private readonly Dictionary<string, ModbusRegisterMapping> _byPointId;
    private readonly IReadOnlyList<RegisterBlock> _blocks;

    public ModbusPlantDriver(IModbusClient client, ModbusOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _client = client;
        _mappings = options.Registers.ToList();
        _byPointId = _mappings.ToDictionary(mapping => mapping.PointId, StringComparer.Ordinal);
        _blocks = RegisterBlockPlanner.Plan(_mappings.Select(mapping => mapping.Address));
    }

    public Task<IReadOnlyDictionary<string, double>> ReadAllAsync(CancellationToken cancellationToken) =>
        TranslateErrorsAsync<IReadOnlyDictionary<string, double>>(async () =>
        {
            var registers = new Dictionary<ushort, ushort>();
            foreach (var block in _blocks)
            {
                var values = await _client.ReadHoldingRegistersAsync(block.StartAddress, block.Count, cancellationToken)
                    .ConfigureAwait(false);
                for (var i = 0; i < values.Length; i++)
                {
                    registers[(ushort)(block.StartAddress + i)] = values[i];
                }
            }

            return _mappings.ToDictionary(
                mapping => mapping.PointId,
                mapping => RegisterValueConverter.ToValue(registers[mapping.Address], mapping),
                StringComparer.Ordinal);
        });

    public Task WriteAsync(string pointId, double value, CancellationToken cancellationToken)
    {
        if (!_byPointId.TryGetValue(pointId, out var mapping) || !mapping.Writable)
        {
            throw new PlantCommunicationException($"Le point « {pointId} » n'est associé à aucun registre inscriptible.");
        }

        return TranslateErrorsAsync(async () =>
        {
            var raw = RegisterValueConverter.ToRaw(value, mapping);
            await _client.WriteSingleRegisterAsync(mapping.Address, raw, cancellationToken).ConfigureAwait(false);
            return true;
        });
    }

    /// <summary>Présente toute erreur d'échange avec l'automate comme une erreur de communication.</summary>
    private static async Task<T> TranslateErrorsAsync<T>(Func<Task<T>> exchange)
    {
        try
        {
            return await exchange().ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is IOException or SocketException or TimeoutException
                                              or ModbusException or ArgumentOutOfRangeException)
        {
            throw new PlantCommunicationException(exception.Message, exception);
        }
    }
}
