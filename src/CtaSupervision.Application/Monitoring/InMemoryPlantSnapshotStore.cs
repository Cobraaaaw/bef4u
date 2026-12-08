using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;

namespace CtaSupervision.Application.Monitoring;

/// <summary>Conserve le dernier état en mémoire ; le remplacement de référence est atomique.</summary>
public sealed class InMemoryPlantSnapshotStore : IPlantSnapshotStore
{
    private PlantSnapshot _current = PlantSnapshot.Empty;

    public PlantSnapshot Current => Volatile.Read(ref _current);

    public void Update(PlantSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        Volatile.Write(ref _current, snapshot);
    }
}
