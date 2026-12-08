using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Application.Monitoring;

/// <summary>Historise les valeurs de la CTA selon la politique d'échantillonnage.</summary>
public sealed class HistoryRecorder(HistorySamplingPolicy policy, IMeasurementRepository repository)
{
    public async Task RecordAsync(PlantState state, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (!state.IsCommunicationOk || !policy.TryAcquire(state.Timestamp))
        {
            return;
        }

        var samples = state.Values
            .Select(pair => new MeasurementSample(state.Timestamp, pair.Key, pair.Value))
            .ToList();

        await repository.AddRangeAsync(samples, cancellationToken).ConfigureAwait(false);
    }
}
