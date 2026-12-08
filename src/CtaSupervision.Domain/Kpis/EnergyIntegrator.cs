namespace CtaSupervision.Domain.Kpis;

/// <summary>Mesure de puissance horodatée, en kW.</summary>
public readonly record struct PowerSample(DateTimeOffset Timestamp, double Kilowatts);

/// <summary>
/// Intègre une série de puissances pour obtenir une énergie (méthode des trapèzes).
/// Un trou trop long entre deux mesures (supervision arrêtée) n'est pas comptabilisé :
/// on ne suppose pas ce qui s'est passé pendant l'interruption.
/// </summary>
public static class EnergyIntegrator
{
    public static readonly TimeSpan DefaultMaximumGap = TimeSpan.FromMinutes(5);

    /// <returns>Énergie en kWh.</returns>
    public static double IntegrateKilowattHours(IEnumerable<PowerSample> samples, TimeSpan maximumGap)
    {
        ArgumentNullException.ThrowIfNull(samples);

        var energy = 0.0;
        PowerSample? previous = null;

        foreach (var sample in samples.OrderBy(sample => sample.Timestamp))
        {
            if (previous is { } last)
            {
                var interval = sample.Timestamp - last.Timestamp;
                if (interval > TimeSpan.Zero && interval <= maximumGap)
                {
                    energy += (last.Kilowatts + sample.Kilowatts) / 2 * interval.TotalHours;
                }
            }

            previous = sample;
        }

        return energy;
    }
}
