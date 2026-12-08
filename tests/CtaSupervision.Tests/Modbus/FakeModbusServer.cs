using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using CtaSupervision.Infrastructure.Modbus;

namespace CtaSupervision.Tests.Modbus;

/// <summary>
/// Faux automate Modbus TCP en mémoire, sur un port local libre :
/// fonctions 0x03 et 0x06, exception « adresse invalide » hors de sa plage de registres.
/// </summary>
internal sealed class FakeModbusServer : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stop = new();
    private readonly Task _acceptLoop;

    public FakeModbusServer(int registerCount = 100)
    {
        Registers = new ushort[registerCount];
        _listener.Start();
        _acceptLoop = AcceptLoopAsync();
    }

    public ushort[] Registers { get; }

    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    /// <summary>Si vrai, le serveur lit les requêtes sans jamais répondre (simulation de panne).</summary>
    public bool IsMute { get; set; }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        _listener.Stop();
        try
        {
            await _acceptLoop;
        }
        catch (Exception exception) when (exception is OperationCanceledException or SocketException or ObjectDisposedException)
        {
            // Arrêt normal du serveur.
        }

        _stop.Dispose();
    }

    private async Task AcceptLoopAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            var client = await _listener.AcceptTcpClientAsync(_stop.Token);
            _ = ServeAsync(client);
        }
    }

    private async Task ServeAsync(TcpClient client)
    {
        using (client)
        {
            var stream = client.GetStream();
            try
            {
                while (!_stop.IsCancellationRequested)
                {
                    var header = new byte[ModbusFrame.HeaderLength];
                    await stream.ReadExactlyAsync(header, _stop.Token);
                    var (transactionId, pduLength) = ModbusFrame.DecodeHeader(header);
                    var request = new byte[pduLength];
                    await stream.ReadExactlyAsync(request, _stop.Token);

                    if (IsMute)
                    {
                        continue;
                    }

                    var response = ModbusFrame.Encode(transactionId, header[6], Handle(request));
                    await stream.WriteAsync(response, _stop.Token);
                }
            }
            catch (Exception exception) when (exception is IOException or OperationCanceledException or EndOfStreamException)
            {
                // Le client s'est déconnecté.
            }
        }
    }

    private byte[] Handle(byte[] request)
    {
        var function = request[0];
        var address = BinaryPrimitives.ReadUInt16BigEndian(request.AsSpan(1));
        var second = BinaryPrimitives.ReadUInt16BigEndian(request.AsSpan(3));

        switch (function)
        {
            case ModbusFrame.ReadHoldingRegistersFunction when address + second <= Registers.Length:
                var response = new byte[2 + (second * 2)];
                response[0] = function;
                response[1] = (byte)(second * 2);
                for (var i = 0; i < second; i++)
                {
                    BinaryPrimitives.WriteUInt16BigEndian(response.AsSpan(2 + (i * 2)), Registers[address + i]);
                }

                return response;

            case ModbusFrame.WriteSingleRegisterFunction when address < Registers.Length:
                Registers[address] = second;
                return request;

            default:
                return [(byte)(function | 0x80), 0x02];
        }
    }
}
