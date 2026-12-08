using CtaSupervision.Application.Models;

namespace CtaSupervision.Application.Abstractions;

/// <summary>Dernier état connu de la CTA, partagé par toute l'application.</summary>
public interface IPlantSnapshotStore
{
    PlantSnapshot Current { get; }

    void Update(PlantSnapshot snapshot);
}
