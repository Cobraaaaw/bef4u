using System.Buffers.Binary;

namespace CtaSupervision.Infrastructure.Modbus;

/// <summary>
/// Encodage et décodage des trames Modbus TCP (en-tête MBAP + PDU), en big-endian.
/// Fonctions prises en charge : 0x03 (lecture de registres de maintien) et 0x06 (écriture d'un registre).
/// </summary>
public static class ModbusFrame
{
    public const byte ReadHoldingRegistersFunction = 0x03;
    public const byte WriteSingleRegisterFunction = 0x06;
    public const int HeaderLength = 7;

    private const byte ExceptionFlag = 0x80;
    private const ushort ProtocolId = 0;

    /// <summary>Trame complète : identifiant de transaction, protocole, longueur, esclave, puis PDU.</summary>
    public static byte[] Encode(ushort transactionId, byte unitId, ReadOnlySpan<byte> pdu)
    {
        var frame = new byte[HeaderLength + pdu.Length];
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(0), transactionId);
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(2), ProtocolId);
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(4), (ushort)(pdu.Length + 1));
        frame[6] = unitId;
        pdu.CopyTo(frame.AsSpan(HeaderLength));
        return frame;
    }

    /// <summary>Lit l'en-tête MBAP et retourne l'identifiant de transaction et la longueur du PDU qui suit.</summary>
    public static (ushort TransactionId, int PduLength) DecodeHeader(ReadOnlySpan<byte> header)
    {
        if (header.Length != HeaderLength)
        {
            throw new ModbusException($"En-tête Modbus de {header.Length} octets au lieu de {HeaderLength}.");
        }

        if (BinaryPrimitives.ReadUInt16BigEndian(header[2..]) != ProtocolId)
        {
            throw new ModbusException("Identifiant de protocole Modbus inattendu.");
        }

        var length = BinaryPrimitives.ReadUInt16BigEndian(header[4..]);
        if (length < 2)
        {
            throw new ModbusException("Longueur de trame Modbus invalide.");
        }

        return (BinaryPrimitives.ReadUInt16BigEndian(header), length - 1);
    }

    public static byte[] ReadHoldingRegistersRequest(ushort address, ushort count) =>
        Pdu(ReadHoldingRegistersFunction, address, count);

    public static byte[] WriteSingleRegisterRequest(ushort address, ushort value) =>
        Pdu(WriteSingleRegisterFunction, address, value);

    public static ushort[] DecodeReadHoldingRegistersResponse(ReadOnlySpan<byte> pdu, ushort expectedCount)
    {
        EnsureNotException(pdu, ReadHoldingRegistersFunction);

        var byteCount = expectedCount * 2;
        if (pdu.Length != 2 + byteCount || pdu[1] != byteCount)
        {
            throw new ModbusException($"Réponse de lecture inattendue : {expectedCount} registres attendus.");
        }

        var registers = new ushort[expectedCount];
        for (var i = 0; i < expectedCount; i++)
        {
            registers[i] = BinaryPrimitives.ReadUInt16BigEndian(pdu[(2 + (i * 2))..]);
        }

        return registers;
    }

    /// <summary>La réponse à une écriture est l'écho de la requête.</summary>
    public static void EnsureWriteSingleRegisterResponse(ReadOnlySpan<byte> pdu, ushort address, ushort value)
    {
        EnsureNotException(pdu, WriteSingleRegisterFunction);

        if (!pdu.SequenceEqual(WriteSingleRegisterRequest(address, value)))
        {
            throw new ModbusException($"L'automate n'a pas confirmé l'écriture du registre {address}.");
        }
    }

    private static byte[] Pdu(byte function, ushort first, ushort second)
    {
        var pdu = new byte[5];
        pdu[0] = function;
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(1), first);
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(3), second);
        return pdu;
    }

    private static void EnsureNotException(ReadOnlySpan<byte> pdu, byte function)
    {
        if (pdu.IsEmpty)
        {
            throw new ModbusException("Réponse Modbus vide.");
        }

        if (pdu[0] == (function | ExceptionFlag))
        {
            throw ModbusException.FromExceptionCode(pdu.Length > 1 ? pdu[1] : (byte)0);
        }

        if (pdu[0] != function)
        {
            throw new ModbusException($"Code fonction inattendu dans la réponse : 0x{pdu[0]:X2}.");
        }
    }
}
