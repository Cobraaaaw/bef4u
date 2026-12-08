using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Alarms;
using CtaSupervision.Application.Models;
using CtaSupervision.Application.Monitoring;
using CtaSupervision.Domain.Alarms;
using CtaSupervision.Domain.Kpis;
using CtaSupervision.Domain.Points;
using CtaSupervision.Tests.TestDoubles;

namespace CtaSupervision.Tests.Application;

[TestFixture]
public sealed class PlantMonitorTests
{
    private IPlantDriver _driver = null!;
    private IAlarmRepository _alarmRepository = null!;
    private IMeasurementRepository _measurementRepository = null!;
    private IPlantSnapshotNotifier _notifier = null!;
    private InMemoryPlantSnapshotStore _store = null!;
    private ManualTimeProvider _time = null!;
    private PlantMonitor _monitor = null!;

    [SetUp]
    public void SetUp()
    {
        _driver = Substitute.For<IPlantDriver>();
        _alarmRepository = Substitute.For<IAlarmRepository>();
        _measurementRepository = Substitute.For<IMeasurementRepository>();
        _notifier = Substitute.For<IPlantSnapshotNotifier>();
        _store = new InMemoryPlantSnapshotStore();
        _time = new ManualTimeProvider(new DateTimeOffset(2026, 12, 8, 9, 0, 0, TimeSpan.Zero));

        _alarmRepository.GetActiveAsync(default).ReturnsForAnyArgs([]);

        var calculator = new ComputedPointsCalculator([new HeatRecoveryEfficiency(), new RecoveredPower()]);
        var options = new MonitoringOptions { HistoryInterval = TimeSpan.FromSeconds(10) };

        _monitor = new PlantMonitor(
            new PlantStateReader(_driver, calculator, _store, _time),
            new AlarmProcessor(new AlarmEvaluator(new DefaultAlarmCatalog()), _alarmRepository),
            new HistoryRecorder(new HistorySamplingPolicy(options), _measurementRepository),
            _store,
            _notifier);
    }

    private void DriverReturns(params (string Id, double Value)[] values) =>
        _driver.ReadAllAsync(default).ReturnsForAnyArgs(values.ToDictionary(v => v.Id, v => v.Value));

    private static (string, double)[] WinterReadings() =>
    [
        (PointIds.OutdoorTemperature, 0),
        (PointIds.AfterWheelTemperature, 16),
        (PointIds.ReturnTemperature, 21),
        (PointIds.WheelSpeed, 100),
        (PointIds.SupplyAirflow, 10_000),
    ];

    [Test]
    public async Task Un_cycle_enrichit_l_etat_le_memorise_et_le_diffuse()
    {
        DriverReturns(WinterReadings());

        var snapshot = await _monitor.RunCycleAsync(CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(snapshot.State.IsCommunicationOk, Is.True);
            Assert.That(snapshot.State.Get(PointIds.HeatRecoveryEfficiency), Is.Not.Null);
            Assert.That(_store.Current, Is.SameAs(snapshot));
        });
        await _notifier.Received(1).PublishAsync(snapshot, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Une_perte_de_communication_conserve_les_dernieres_valeurs_marquees_perimees()
    {
        DriverReturns(WinterReadings());
        await _monitor.RunCycleAsync(CancellationToken.None);
        _driver.ReadAllAsync(default).ReturnsForAnyArgs<IReadOnlyDictionary<string, double>>(
            _ => throw new PlantCommunicationException("timeout"));

        var snapshot = await _monitor.RunCycleAsync(CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(snapshot.State.IsCommunicationOk, Is.False);
            Assert.That(snapshot.State.Get(PointIds.OutdoorTemperature), Is.Zero);
        });
    }

    [Test]
    public async Task L_historique_est_enregistre_au_plus_une_fois_par_intervalle()
    {
        DriverReturns(WinterReadings());

        await _monitor.RunCycleAsync(CancellationToken.None);
        _time.Advance(TimeSpan.FromSeconds(2));
        await _monitor.RunCycleAsync(CancellationToken.None);
        _time.Advance(TimeSpan.FromSeconds(10));
        await _monitor.RunCycleAsync(CancellationToken.None);

        await _measurementRepository.ReceivedWithAnyArgs(2).AddRangeAsync(default!, default);
    }

    [Test]
    public async Task Les_transitions_d_alarme_sont_enregistrees()
    {
        DriverReturns((PointIds.FireAlarm, 1));

        await _monitor.RunCycleAsync(CancellationToken.None);

        await _alarmRepository.Received(1).RecordAsync(
            Arg.Is<IReadOnlyCollection<AlarmTransition>>(t => t.Single().Alarm.Code == DefaultAlarmCatalog.FireAlarm),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Les_alarmes_actives_sont_jointes_a_l_etat_diffuse()
    {
        DriverReturns(WinterReadings());
        AlarmEvent active = new(1, "X", "Test", AlarmSeverity.Warning, _time.GetUtcNow(), null, null, null);
        _alarmRepository.GetActiveAsync(default).ReturnsForAnyArgs([active]);

        var snapshot = await _monitor.RunCycleAsync(CancellationToken.None);

        Assert.That(snapshot.ActiveAlarms, Is.EquivalentTo(new[] { active }));
    }
}
