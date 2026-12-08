namespace CtaSupervision.Application.Monitoring;

/// <summary>Décide quand historiser : au plus une fois par intervalle configuré.</summary>
/// <remarks>Instance avec état : à enregistrer comme singleton.</remarks>
public sealed class HistorySamplingPolicy(MonitoringOptions options)
{
    private DateTimeOffset? _lastRecorded;
    private readonly Lock _sync = new();

    public bool TryAcquire(DateTimeOffset timestamp)
    {
        lock (_sync)
        {
            if (_lastRecorded is { } last && timestamp - last < options.HistoryInterval)
            {
                return false;
            }

            _lastRecorded = timestamp;
            return true;
        }
    }
}
