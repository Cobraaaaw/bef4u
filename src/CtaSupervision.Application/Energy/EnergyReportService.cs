using CtaSupervision.Application.Abstractions;
using CtaSupervision.Domain.Kpis;
using CtaSupervision.Domain.Points;

namespace CtaSupervision.Application.Energy;

/// <summary>Énergie récupérée par la roue sur une journée (heure locale).</summary>
public sealed record DailyEnergy(DateOnly Day, double RecoveredKilowattHours);

public interface IEnergyReportService
{
    /// <summary>Énergie récupérée chaque jour, du plus ancien au plus récent, aujourd'hui compris.</summary>
    Task<IReadOnlyList<DailyEnergy>> GetDailyRecoveredEnergyAsync(int days, CancellationToken cancellationToken);
}

public sealed class EnergyReportService(IMeasurementRepository repository, TimeProvider timeProvider) : IEnergyReportService
{
    public const int MaximumDays = 31;

    public async Task<IReadOnlyList<DailyEnergy>> GetDailyRecoveredEnergyAsync(int days, CancellationToken cancellationToken)
    {
        var dayCount = Math.Clamp(days, 1, MaximumDays);
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        var firstDay = today.AddDays(1 - dayCount);

        var since = StartOfLocalDay(firstDay);
        var samples = await repository
            .GetSeriesAsync(PointIds.RecoveredPower, since, timeProvider.GetUtcNow(), cancellationToken)
            .ConfigureAwait(false);

        var samplesByDay = samples.ToLookup(sample => LocalDayOf(sample.Timestamp));

        return Enumerable.Range(0, dayCount)
            .Select(offset => firstDay.AddDays(offset))
            .Select(day => new DailyEnergy(
                day,
                EnergyIntegrator.IntegrateKilowattHours(
                    samplesByDay[day].Select(sample => new PowerSample(sample.Timestamp, sample.Value)),
                    EnergyIntegrator.DefaultMaximumGap)))
            .ToList();
    }

    private DateOnly LocalDayOf(DateTimeOffset timestamp) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(timestamp, timeProvider.LocalTimeZone).DateTime);

    private DateTimeOffset StartOfLocalDay(DateOnly day)
    {
        var localMidnight = day.ToDateTime(TimeOnly.MinValue);
        return new DateTimeOffset(localMidnight, timeProvider.LocalTimeZone.GetUtcOffset(localMidnight));
    }
}
