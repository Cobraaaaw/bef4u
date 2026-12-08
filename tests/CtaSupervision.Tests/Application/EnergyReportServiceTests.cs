using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Energy;
using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Points;
using CtaSupervision.Tests.TestDoubles;

namespace CtaSupervision.Tests.Application;

[TestFixture]
public sealed class EnergyReportServiceTests
{
    // Mardi 8 décembre 2026, 12 h à Bruxelles (UTC+1).
    private static readonly DateTimeOffset Now = new(2026, 12, 8, 11, 0, 0, TimeSpan.Zero);
    private static readonly TimeZoneInfo Brussels = TimeZoneInfo.CreateCustomTimeZone("Test+1", TimeSpan.FromHours(1), "Test+1", "Test+1");

    private static List<MeasurementSample> OneHourAt(DateTimeOffset start, double kilowatts) =>
        Enumerable.Range(0, 61)
            .Select(minute => new MeasurementSample(start.AddMinutes(minute), PointIds.RecoveredPower, kilowatts))
            .ToList();

    [Test]
    public async Task L_energie_est_regroupee_par_jour_local()
    {
        var repository = Substitute.For<IMeasurementRepository>();
        // 23 h 30 UTC le 7 = 0 h 30 le 8 à Bruxelles : doit compter pour le 8.
        var samples = OneHourAt(new DateTimeOffset(2026, 12, 6, 12, 0, 0, TimeSpan.Zero), 10)
            .Concat(OneHourAt(new DateTimeOffset(2026, 12, 7, 23, 30, 0, TimeSpan.Zero), 20))
            .ToList();
        repository.GetSeriesAsync(default!, default, default, default).ReturnsForAnyArgs(samples);
        var service = new EnergyReportService(repository, new ManualTimeProvider(Now, Brussels));

        var report = await service.GetDailyRecoveredEnergyAsync(3, CancellationToken.None);

        Assert.That(report.Select(day => (day.Day, Math.Round(day.RecoveredKilowattHours, 3))), Is.EqualTo(
        [
            (new DateOnly(2026, 12, 6), 10.0),
            (new DateOnly(2026, 12, 7), 0.0),
            (new DateOnly(2026, 12, 8), 20.0),
        ]));
    }

    [Test]
    public async Task La_periode_demandee_est_bornee()
    {
        var repository = Substitute.For<IMeasurementRepository>();
        repository.GetSeriesAsync(default!, default, default, default).ReturnsForAnyArgs([]);
        var service = new EnergyReportService(repository, new ManualTimeProvider(Now, Brussels));

        var report = await service.GetDailyRecoveredEnergyAsync(365, CancellationToken.None);

        Assert.That(report, Has.Count.EqualTo(EnergyReportService.MaximumDays));
    }
}
