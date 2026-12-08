using CtaSupervision.Domain.Points;

namespace CtaSupervision.Application.Scheduling;

/// <summary>
/// Mémorise le dernier mode demandé par le planning. Le planning n'agit qu'au
/// changement de plage : une dérogation manuelle reste donc en vigueur
/// jusqu'à la plage suivante.
/// </summary>
/// <remarks>Instance avec état : à enregistrer comme singleton.</remarks>
public sealed class ScheduleTracker
{
    private readonly Lock _sync = new();
    private OperatingMode? _lastRequested;

    /// <summary>Retourne vrai si le mode demandé diffère du précédent, et le mémorise.</summary>
    public bool TryRegisterChange(OperatingMode requested)
    {
        lock (_sync)
        {
            if (_lastRequested == requested)
            {
                return false;
            }

            _lastRequested = requested;
            return true;
        }
    }

    /// <summary>Oublie le dernier mode : à la réactivation, le planning s'appliquera immédiatement.</summary>
    public void Reset()
    {
        lock (_sync)
        {
            _lastRequested = null;
        }
    }
}
