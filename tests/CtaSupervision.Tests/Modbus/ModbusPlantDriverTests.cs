using CtaSupervision.Application.Abstractions;
using CtaSupervision.Domain.Points;
using CtaSupervision.Infrastructure.Modbus;
using Microsoft.Extensions.Configuration;

namespace CtaSupervision.Tests.Modbus;

/// <summary>Tests de bout en bout : pilote + vrai client TCP + faux automate.</summary>
[TestFixture]
public sealed class ModbusPlantDriverTests
{
    private FakeModbusServer _server = null!;
    private ModbusTcpClient _client = null!;
    private ModbusPlantDriver _driver = null!;

    private static ModbusOptions Options(int port)
    {
        var options = new ModbusOptions { Port = port, Timeout = TimeSpan.FromMilliseconds(500) };
        options.Registers.Add(new ModbusRegisterMapping { PointId = PointIds.OutdoorTemperature, Address = 0, Scale = 10, IsSigned = true });
        options.Registers.Add(new ModbusRegisterMapping { PointId = PointIds.SupplyTemperature, Address = 2, Scale = 10, IsSigned = true });
        options.Registers.Add(new ModbusRegisterMapping { PointId = PointIds.Co2, Address = 5 });
        options.Registers.Add(new ModbusRegisterMapping { PointId = PointIds.SupplyTemperatureSetpoint, Address = 41, Scale = 10, Writable = true });
        return options;
    }

    [SetUp]
    public void SetUp()
    {
        _server = new FakeModbusServer();
        var options = Options(_server.Port);
        _client = new ModbusTcpClient(options);
        _driver = new ModbusPlantDriver(_client, options);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _client.DisposeAsync();
        await _server.DisposeAsync();
    }

    [Test]
    public async Task Les_registres_sont_lus_et_convertis_en_valeurs_physiques()
    {
        _server.Registers[0] = unchecked((ushort)(short)-35);
        _server.Registers[2] = 192;
        _server.Registers[5] = 850;
        _server.Registers[41] = 190;

        var values = await _driver.ReadAllAsync(CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(values[PointIds.OutdoorTemperature], Is.EqualTo(-3.5));
            Assert.That(values[PointIds.SupplyTemperature], Is.EqualTo(19.2));
            Assert.That(values[PointIds.Co2], Is.EqualTo(850));
            Assert.That(values[PointIds.SupplyTemperatureSetpoint], Is.EqualTo(19.0));
        });
    }

    [Test]
    public async Task Une_consigne_est_ecrite_dans_son_registre()
    {
        await _driver.WriteAsync(PointIds.SupplyTemperatureSetpoint, 21.5, CancellationToken.None);

        Assert.That(_server.Registers[41], Is.EqualTo(215));
    }

    [Test]
    public void Ecrire_un_point_non_inscriptible_est_refuse_sans_contacter_l_automate()
    {
        Assert.ThrowsAsync<PlantCommunicationException>(() => _driver.WriteAsync(PointIds.Co2, 600, CancellationToken.None));
    }

    [Test]
    public void Un_automate_muet_provoque_une_erreur_de_communication_apres_le_delai()
    {
        _server.IsMute = true;

        var exception = Assert.ThrowsAsync<PlantCommunicationException>(() => _driver.ReadAllAsync(CancellationToken.None));

        Assert.That(exception!.InnerException, Is.TypeOf<TimeoutException>());
    }

    [Test]
    public async Task Le_client_se_reconnecte_apres_une_panne()
    {
        _server.IsMute = true;
        Assert.ThrowsAsync<PlantCommunicationException>(() => _driver.ReadAllAsync(CancellationToken.None));

        _server.IsMute = false;
        var values = await _driver.ReadAllAsync(CancellationToken.None);

        Assert.That(values, Has.Count.EqualTo(4));
    }

    [Test]
    public async Task Une_adresse_absente_de_l_automate_est_une_erreur_de_communication()
    {
        await using var smallServer = new FakeModbusServer(registerCount: 10);
        var options = Options(smallServer.Port);
        await using var client = new ModbusTcpClient(options);
        var driver = new ModbusPlantDriver(client, options);

        var exception = Assert.ThrowsAsync<PlantCommunicationException>(() => driver.ReadAllAsync(CancellationToken.None));

        Assert.That(exception!.InnerException, Is.TypeOf<ModbusException>());
    }

    [Test]
    public void La_table_des_registres_se_lit_depuis_la_configuration()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Modbus:Host"] = "10.0.0.5",
                ["Modbus:Registers:0:PointId"] = PointIds.Co2,
                ["Modbus:Registers:0:Address"] = "5",
                ["Modbus:Registers:1:PointId"] = PointIds.Co2Setpoint,
                ["Modbus:Registers:1:Address"] = "42",
                ["Modbus:Registers:1:Writable"] = "true",
            })
            .Build();

        var options = configuration.GetSection(ModbusOptions.SectionName).Get<ModbusOptions>()!;

        Assert.Multiple(() =>
        {
            Assert.That(options.Host, Is.EqualTo("10.0.0.5"));
            Assert.That(options.Registers, Has.Count.EqualTo(2));
            Assert.That(options.Registers[1].Writable, Is.True);
        });
    }
}
