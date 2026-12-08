using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Alarms;
using CtaSupervision.Domain.Alarms.Conditions;
using CtaSupervision.Domain.Points;
using CtaSupervision.Domain.Scheduling;
using CtaSupervision.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CtaSupervision.Tests.Infrastructure;

[TestFixture]
public sealed class RepositoryTests
{
    private static readonly DateTimeOffset T0 = new(2026, 12, 8, 9, 0, 0, TimeSpan.Zero);
    private static readonly AlarmDefinition Alarm = new("TEST", "Alarme de test", AlarmSeverity.Warning,
        new DigitalCondition("P"), TimeSpan.Zero);

    private SqliteTestDatabase _database = null!;

    [SetUp]
    public void SetUp() => _database = new SqliteTestDatabase();

    [TearDown]
    public void TearDown() => _database.Dispose();

    [Test]
    public async Task Une_alarme_apparait_puis_disparait()
    {
        await using (var context = _database.CreateContext())
        {
            var repository = new EfAlarmRepository(context);
            await repository.RecordAsync([new AlarmTransition(Alarm, AlarmTransitionKind.Raised, T0)], CancellationToken.None);
            Assert.That(await repository.GetActiveAsync(CancellationToken.None), Has.Count.EqualTo(1));
        }

        await using (var context = _database.CreateContext())
        {
            var repository = new EfAlarmRepository(context);
            await repository.RecordAsync(
                [new AlarmTransition(Alarm, AlarmTransitionKind.Cleared, T0.AddMinutes(1))], CancellationToken.None);

            var history = await repository.GetHistoryAsync(10, CancellationToken.None);
            Assert.Multiple(async () =>
            {
                Assert.That(await repository.GetActiveAsync(CancellationToken.None), Is.Empty);
                Assert.That(history.Single().ClearedAt, Is.EqualTo(T0.AddMinutes(1)));
            });
        }
    }

    [Test]
    public async Task Une_alarme_ne_s_acquitte_qu_une_fois()
    {
        await using var context = _database.CreateContext();
        var repository = new EfAlarmRepository(context);
        await repository.RecordAsync([new AlarmTransition(Alarm, AlarmTransitionKind.Raised, T0)], CancellationToken.None);
        var id = (await repository.GetActiveAsync(CancellationToken.None)).Single().Id;

        var first = await repository.AcknowledgeAsync(id, "technicien", T0, CancellationToken.None);
        var second = await repository.AcknowledgeAsync(id, "technicien", T0, CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
        });
    }

    [Test]
    public async Task CloseAllActive_clot_les_alarmes_orphelines()
    {
        await using var context = _database.CreateContext();
        var repository = new EfAlarmRepository(context);
        await repository.RecordAsync([new AlarmTransition(Alarm, AlarmTransitionKind.Raised, T0)], CancellationToken.None);

        await repository.CloseAllActiveAsync(T0.AddHours(1), CancellationToken.None);

        Assert.That(await repository.GetActiveAsync(CancellationToken.None), Is.Empty);
    }

    [Test]
    public async Task Une_serie_est_filtree_par_point_et_periode_puis_triee()
    {
        await using var context = _database.CreateContext();
        var repository = new EfMeasurementRepository(context);
        await repository.AddRangeAsync(
        [
            new MeasurementSample(T0.AddMinutes(2), "A", 3),
            new MeasurementSample(T0, "A", 1),
            new MeasurementSample(T0.AddMinutes(1), "B", 99),
            new MeasurementSample(T0.AddHours(2), "A", 50),
        ], CancellationToken.None);

        var series = await repository.GetSeriesAsync("A", T0, T0.AddHours(1), CancellationToken.None);

        Assert.That(series.Select(sample => sample.Value), Is.EqualTo([1.0, 3.0]));
    }

    [Test]
    public async Task Le_journal_d_audit_restitue_les_dernieres_modifications_en_premier()
    {
        await using var context = _database.CreateContext();
        var auditLog = new EfAuditLog(context);
        await auditLog.RecordAsync(new AuditEntry(T0, "a", "P", null, 1), CancellationToken.None);
        await auditLog.RecordAsync(new AuditEntry(T0.AddMinutes(1), "b", "P", 1, 2), CancellationToken.None);

        var recent = await auditLog.GetRecentAsync(1, CancellationToken.None);

        Assert.That(recent.Single().User, Is.EqualTo("b"));
    }

    [Test]
    public async Task Deux_comptes_ne_peuvent_pas_avoir_le_meme_identifiant()
    {
        await using var context = _database.CreateContext();
        var repository = new EfUserAccountRepository(context);
        await repository.AddAsync(new UserAccount(0, "alice", "Alice", "Viewer", "hash"), CancellationToken.None);

        Assert.ThrowsAsync<DbUpdateException>(() =>
            repository.AddAsync(new UserAccount(0, "alice", "Alice bis", "Viewer", "hash"), CancellationToken.None));
    }

    [Test]
    public async Task Les_plages_du_planning_sont_triees_du_lundi_au_dimanche()
    {
        await using var context = _database.CreateContext();
        var repository = new EfScheduleRepository(context);
        await repository.AddSlotAsync(new ScheduleSlot(0, DayOfWeek.Sunday, new TimeOnly(8, 0), new TimeOnly(12, 0), OperatingMode.Comfort), CancellationToken.None);
        await repository.AddSlotAsync(new ScheduleSlot(0, DayOfWeek.Monday, new TimeOnly(13, 0), new TimeOnly(18, 0), OperatingMode.Comfort), CancellationToken.None);
        await repository.AddSlotAsync(new ScheduleSlot(0, DayOfWeek.Monday, new TimeOnly(7, 0), new TimeOnly(12, 0), OperatingMode.Comfort), CancellationToken.None);

        var slots = await repository.GetSlotsAsync(CancellationToken.None);

        Assert.That(slots.Select(slot => (slot.Day, slot.Start.Hour)),
            Is.EqualTo([(DayOfWeek.Monday, 7), (DayOfWeek.Monday, 13), (DayOfWeek.Sunday, 8)]));
    }

    [Test]
    public async Task Les_reglages_du_planning_sont_crees_puis_mis_a_jour()
    {
        await using var context = _database.CreateContext();
        var repository = new EfScheduleRepository(context);

        var initial = await repository.GetSettingsAsync(CancellationToken.None);
        await repository.SaveSettingsAsync(new ScheduleSettings(true, OperatingMode.Off), CancellationToken.None);
        await repository.SaveSettingsAsync(new ScheduleSettings(true, OperatingMode.Economy), CancellationToken.None);

        Assert.Multiple(async () =>
        {
            Assert.That(initial, Is.EqualTo(ScheduleSettings.Default));
            Assert.That(await repository.GetSettingsAsync(CancellationToken.None), Is.EqualTo(new ScheduleSettings(true, OperatingMode.Economy)));
        });
    }

    [Test]
    public async Task La_purge_ne_supprime_que_les_mesures_anterieures_a_la_date_limite()
    {
        await using var context = _database.CreateContext();
        var repository = new EfMeasurementRepository(context);
        await repository.AddRangeAsync(
        [
            new MeasurementSample(T0.AddDays(-40), "A", 1),
            new MeasurementSample(T0.AddDays(-31), "A", 2),
            new MeasurementSample(T0.AddDays(-1), "A", 3),
        ], CancellationToken.None);

        var deleted = await repository.DeleteOlderThanAsync(T0.AddDays(-30), CancellationToken.None);
        var remaining = await repository.GetSeriesAsync("A", T0.AddDays(-100), T0, CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(deleted, Is.EqualTo(2));
            Assert.That(remaining.Select(sample => sample.Value), Is.EqualTo([3.0]));
        });
    }
}
