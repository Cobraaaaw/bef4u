using CtaSupervision.Application.Scheduling;
using CtaSupervision.Application.Setpoints;
using CtaSupervision.Domain.Common;
using CtaSupervision.Domain.Points;
using CtaSupervision.Domain.Scheduling;
using CtaSupervision.Tests.TestDoubles;

namespace CtaSupervision.Tests.Application;

[TestFixture]
public sealed class ScheduleExecutorTests
{
    // Lundi 7 décembre 2026, 8 h UTC. Les tests s'exécutent avec le fuseau local de la machine :
    // on raisonne donc sur l'heure locale correspondante.
    private static readonly DateTimeOffset MondayMorning = new(2026, 12, 7, 8, 0, 0, TimeSpan.Zero);

    private IScheduleService _scheduleService = null!;
    private ISetpointService _setpointService = null!;
    private ManualTimeProvider _time = null!;
    private ScheduleExecutor _executor = null!;

    [SetUp]
    public void SetUp()
    {
        _scheduleService = Substitute.For<IScheduleService>();
        _setpointService = Substitute.For<ISetpointService>();
        _time = new ManualTimeProvider(MondayMorning);
        _executor = new ScheduleExecutor(_scheduleService, _setpointService, new ScheduleTracker(), _time);

        _setpointService.ChangeOnBehalfAsync(default!, default, default!, default)
            .ReturnsForAnyArgs(OperationResult.Success());
    }

    private void GivenSchedule(bool enabled, OperatingMode modeNow)
    {
        var localNow = _time.GetLocalNow().DateTime;
        var slot = new ScheduleSlot(1, localNow.DayOfWeek, TimeOnly.MinValue, TimeOnly.MaxValue, modeNow);
        _scheduleService.GetSettingsAsync(default).ReturnsForAnyArgs(new ScheduleSettings(enabled, OperatingMode.Economy));
        _scheduleService.GetScheduleAsync(default).ReturnsForAnyArgs(new WeeklySchedule([slot], OperatingMode.Economy));
    }

    [Test]
    public async Task Un_planning_inactif_ne_fait_rien()
    {
        GivenSchedule(enabled: false, OperatingMode.Comfort);

        var result = await _executor.RunAsync(CancellationToken.None);

        Assert.That(result, Is.Null);
        await _setpointService.DidNotReceiveWithAnyArgs().ChangeOnBehalfAsync(default!, default, default!, default);
    }

    [Test]
    public async Task Le_mode_du_planning_est_applique_au_nom_du_planning()
    {
        GivenSchedule(enabled: true, OperatingMode.Comfort);

        await _executor.RunAsync(CancellationToken.None);

        await _setpointService.Received(1).ChangeOnBehalfAsync(
            PointIds.OperatingMode, (int)OperatingMode.Comfort, ScheduleExecutor.Actor, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Le_mode_n_est_reapplique_qu_au_changement_de_plage_pour_respecter_les_derogations()
    {
        GivenSchedule(enabled: true, OperatingMode.Comfort);
        await _executor.RunAsync(CancellationToken.None);

        var second = await _executor.RunAsync(CancellationToken.None);
        GivenSchedule(enabled: true, OperatingMode.Off);
        await _executor.RunAsync(CancellationToken.None);

        Assert.That(second, Is.Null);
        await _setpointService.ReceivedWithAnyArgs(2).ChangeOnBehalfAsync(default!, default, default!, default);
    }

    [Test]
    public async Task Un_echec_d_ecriture_sera_retente_au_passage_suivant()
    {
        GivenSchedule(enabled: true, OperatingMode.Comfort);
        _setpointService.ChangeOnBehalfAsync(default!, default, default!, default)
            .ReturnsForAnyArgs(OperationResult.Failure("hors ligne"), OperationResult.Success());

        await _executor.RunAsync(CancellationToken.None);
        var retry = await _executor.RunAsync(CancellationToken.None);

        Assert.That(retry?.IsSuccess, Is.True);
    }
}
