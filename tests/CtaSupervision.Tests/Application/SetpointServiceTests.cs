using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Application.Monitoring;
using CtaSupervision.Application.Setpoints;
using CtaSupervision.Domain.Points;
using CtaSupervision.Tests.TestDoubles;

namespace CtaSupervision.Tests.Application;

[TestFixture]
public sealed class SetpointServiceTests
{
    private IPlantDriver _driver = null!;
    private IAuditLog _auditLog = null!;
    private SetpointService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _driver = Substitute.For<IPlantDriver>();
        _auditLog = Substitute.For<IAuditLog>();

        var store = new InMemoryPlantSnapshotStore();
        store.Update(new PlantSnapshot(
            new PlantStateBuilder().With(PointIds.SupplyTemperatureSetpoint, 19).Build(), []));

        var user = Substitute.For<ICurrentUser>();
        user.Name.Returns("technicien");

        _service = new SetpointService(
            new DefaultPointCatalog(), _driver, store, _auditLog, user, new ManualTimeProvider(PlantStateBuilder.DefaultTime));
    }

    [Test]
    public async Task Une_consigne_valide_est_ecrite_puis_tracee()
    {
        var result = await _service.ChangeAsync(PointIds.SupplyTemperatureSetpoint, 21, CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        await _driver.Received(1).WriteAsync(PointIds.SupplyTemperatureSetpoint, 21, Arg.Any<CancellationToken>());
        await _auditLog.Received(1).RecordAsync(
            Arg.Is<AuditEntry>(entry => entry.User == "technicien" && entry.PreviousValue == 19 && entry.NewValue == 21),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Une_consigne_hors_bornes_n_atteint_jamais_l_automate()
    {
        var result = await _service.ChangeAsync(PointIds.SupplyTemperatureSetpoint, 40, CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        await _driver.DidNotReceiveWithAnyArgs().WriteAsync(default!, default, default);
        await _auditLog.DidNotReceiveWithAnyArgs().RecordAsync(default!, default);
    }

    [Test]
    public async Task Un_point_inconnu_est_refuse()
    {
        var result = await _service.ChangeAsync("Inconnu", 1, CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
    }

    [Test]
    public async Task Un_refus_de_l_automate_est_signale_sans_trace_d_audit()
    {
        _driver.WriteAsync(default!, default, default)
            .ReturnsForAnyArgs(Task.FromException(new PlantCommunicationException("hors ligne")));

        var result = await _service.ChangeAsync(PointIds.SupplyTemperatureSetpoint, 21, CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("hors ligne"));
        await _auditLog.DidNotReceiveWithAnyArgs().RecordAsync(default!, default);
    }
}
