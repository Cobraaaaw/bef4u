using System.Net.Sockets;

namespace CtaSupervision.Infrastructure.Modbus;

/// <summary>
/// Client Modbus TCP : une connexion persistante, rouverte automatiquement après une erreur,
/// et une seule requête à la fois (beaucoup d'automates ne gèrent pas les requêtes simultanées).
/// </summary>
public sealed class ModbusTcpClient(ModbusOptions options) : IModbusClient, IAsyncDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private TcpClient? _tcpClient;
    private ushort _transactionId;

    public async Task<ushort[]> ReadHoldingRegistersAsync(ushort startAddress, ushort count, CancellationToken cancellationToken)
    {
        var response = await ExchangeAsync(ModbusFrame.ReadHoldingRegistersRequest(startAddress, count), cancellationToken)
            .ConfigureAwait(false);
        return ModbusFrame.DecodeReadHoldingRegistersResponse(response, count);
    }

    public async Task WriteSingleRegisterAsync(ushort address, ushort value, CancellationToken cancellationToken)
    {
        var response = await ExchangeAsync(ModbusFrame.WriteSingleRegisterRequest(address, value), cancellationToken)
            .ConfigureAwait(false);
        ModbusFrame.EnsureWriteSingleRegisterResponse(response, address, value);
    }

    public async ValueTask DisposeAsync()
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            Disconnect();
        }
        finally
        {
            _gate.Release();
            _gate.Dispose();
        }
    }

    /// <summary>Envoie un PDU et retourne le PDU de la réponse correspondante.</summary>
    private async Task<byte[]> ExchangeAsync(byte[] requestPdu, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(options.Timeout);

        try
        {
            var stream = await GetStreamAsync(timeout.Token).ConfigureAwait(false);
            var transactionId = unchecked(++_transactionId);

            await stream.WriteAsync(ModbusFrame.Encode(transactionId, options.UnitId, requestPdu), timeout.Token).ConfigureAwait(false);

            var header = new byte[ModbusFrame.HeaderLength];
            await stream.ReadExactlyAsync(header, timeout.Token).ConfigureAwait(false);
            var (responseId, pduLength) = ModbusFrame.DecodeHeader(header);
            if (responseId != transactionId)
            {
                throw new ModbusException($"Réponse à la transaction {responseId} reçue au lieu de {transactionId}.");
            }

            var pdu = new byte[pduLength];
            await stream.ReadExactlyAsync(pdu, timeout.Token).ConfigureAwait(false);
            return pdu;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            Disconnect();
            throw new TimeoutException($"L'automate {options.Host}:{options.Port} n'a pas répondu en {options.Timeout.TotalSeconds} s.");
        }
        catch (Exception exception) when (exception is IOException or SocketException or ModbusException)
        {
            // Après une erreur, l'état du flux est incertain : on repartira d'une connexion neuve.
            Disconnect();
            throw;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<NetworkStream> GetStreamAsync(CancellationToken cancellationToken)
    {
        if (_tcpClient is { Connected: true })
        {
            return _tcpClient.GetStream();
        }

        Disconnect();
        var client = new TcpClient { NoDelay = true };
        try
        {
            await client.ConnectAsync(options.Host, options.Port, cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            client.Dispose();
            throw;
        }

        _tcpClient = client;
        return client.GetStream();
    }

    private void Disconnect()
    {
        _tcpClient?.Dispose();
        _tcpClient = null;
    }
}
