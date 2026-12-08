using CtaSupervision.Infrastructure.Modbus;

namespace CtaSupervision.Tests.Modbus;

[TestFixture]
public sealed class ModbusCodecTests
{
    [Test]
    public void Une_requete_de_lecture_est_encodee_selon_la_norme()
    {
        var frame = ModbusFrame.Encode(0x0102, 0x11, ModbusFrame.ReadHoldingRegistersRequest(0x006B, 3));

        // Transaction 0x0102, protocole 0, longueur 6, esclave 0x11, fonction 3, adresse 0x006B, quantité 3.
        Assert.That(frame, Is.EqualTo(new byte[] { 0x01, 0x02, 0x00, 0x00, 0x00, 0x06, 0x11, 0x03, 0x00, 0x6B, 0x00, 0x03 }));
    }

    [Test]
    public void Une_reponse_de_lecture_est_decodee_en_big_endian()
    {
        byte[] pdu = [0x03, 0x04, 0x00, 0xC8, 0xFF, 0x9C];

        var registers = ModbusFrame.DecodeReadHoldingRegistersResponse(pdu, 2);

        Assert.That(registers, Is.EqualTo(new ushort[] { 200, 0xFF9C }));
    }

    [Test]
    public void Une_reponse_d_exception_devient_une_ModbusException()
    {
        byte[] pdu = [0x83, 0x02];

        var exception = Assert.Throws<ModbusException>(() => ModbusFrame.DecodeReadHoldingRegistersResponse(pdu, 1));

        Assert.That(exception!.Message, Does.Contain("Adresse"));
    }

    [Test]
    public void Une_reponse_de_longueur_inattendue_est_refusee()
    {
        byte[] pdu = [0x03, 0x02, 0x00, 0x01];

        Assert.Throws<ModbusException>(() => ModbusFrame.DecodeReadHoldingRegistersResponse(pdu, 2));
    }

    [Test]
    public void L_ecriture_est_confirmee_par_l_echo_de_la_requete()
    {
        var echo = ModbusFrame.WriteSingleRegisterRequest(40, 215);

        Assert.Multiple(() =>
        {
            Assert.DoesNotThrow(() => ModbusFrame.EnsureWriteSingleRegisterResponse(echo, 40, 215));
            Assert.Throws<ModbusException>(() => ModbusFrame.EnsureWriteSingleRegisterResponse(echo, 40, 216));
        });
    }

    [Test]
    public void L_en_tete_donne_la_transaction_et_la_longueur_du_pdu()
    {
        byte[] header = [0x00, 0x07, 0x00, 0x00, 0x00, 0x05, 0x01];

        Assert.That(ModbusFrame.DecodeHeader(header), Is.EqualTo(((ushort)7, 4)));
    }

    [TestCase((ushort)215, 10, false, 21.5)]
    [TestCase((ushort)0xFFCE, 10, true, -5.0)]
    [TestCase((ushort)0xFFCE, 1, false, 65486.0)]
    [TestCase((ushort)900, 1, false, 900.0)]
    public void Conversion_brut_vers_valeur(ushort raw, double scale, bool isSigned, double expected)
    {
        var mapping = new ModbusRegisterMapping { Scale = scale, IsSigned = isSigned };

        Assert.That(RegisterValueConverter.ToValue(raw, mapping), Is.EqualTo(expected));
    }

    [TestCase(21.5, 10, false, (ushort)215)]
    [TestCase(-5.0, 10, true, (ushort)0xFFCE)]
    [TestCase(19.04, 10, false, (ushort)190)]
    public void Conversion_valeur_vers_brut(double value, double scale, bool isSigned, ushort expected)
    {
        var mapping = new ModbusRegisterMapping { Scale = scale, IsSigned = isSigned };

        Assert.That(RegisterValueConverter.ToRaw(value, mapping), Is.EqualTo(expected));
    }

    [Test]
    public void Une_valeur_qui_ne_tient_pas_dans_le_registre_est_refusee()
    {
        var mapping = new ModbusRegisterMapping { Scale = 10, IsSigned = false };

        Assert.Throws<ArgumentOutOfRangeException>(() => RegisterValueConverter.ToRaw(-1, mapping));
    }

    [Test]
    public void Les_registres_proches_sont_lus_en_un_seul_bloc()
    {
        var blocks = RegisterBlockPlanner.Plan([0, 1, 2, 5, 40, 41, 300]);

        Assert.That(blocks, Is.EqualTo(new[]
        {
            new RegisterBlock(0, 6),
            new RegisterBlock(40, 2),
            new RegisterBlock(300, 1),
        }));
    }

    [Test]
    public void Un_bloc_ne_depasse_jamais_125_registres()
    {
        var addresses = Enumerable.Range(0, 300).Select(i => (ushort)i);

        var blocks = RegisterBlockPlanner.Plan(addresses);

        Assert.Multiple(() =>
        {
            Assert.That(blocks.All(block => block.Count <= RegisterBlockPlanner.MaximumRegistersPerRequest), Is.True);
            Assert.That(blocks.Sum(block => block.Count), Is.EqualTo(300));
        });
    }
}
