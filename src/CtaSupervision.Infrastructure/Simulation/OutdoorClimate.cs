namespace CtaSupervision.Infrastructure.Simulation;

/// <summary>
/// Température extérieure : profil sinusoïdal sur 24 h (minimum vers 3 h,
/// maximum vers 15 h), sauf si une valeur est imposée.
/// </summary>
public sealed class OutdoorClimate(SimulationOptions options)
{
    private const double HoursPerDay = 24;
    private const double WarmestHour = 15;

    public double? Override { get; set; }

    public double TemperatureAt(DateTimeOffset localTime)
    {
        if (Override is { } forced)
        {
            return forced;
        }

        var hour = localTime.TimeOfDay.TotalHours;
        var phase = 2 * Math.PI * (hour - WarmestHour) / HoursPerDay;
        return options.MeanOutdoorTemperature + (options.OutdoorTemperatureAmplitude * Math.Cos(phase));
    }
}
