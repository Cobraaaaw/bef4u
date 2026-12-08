using CtaSupervision.Application.Models;

namespace CtaSupervision.Application.Abstractions;

/// <summary>Diffuse chaque nouvel état aux clients connectés (temps réel).</summary>
public interface IPlantSnapshotNotifier
{
    Task PublishAsync(PlantSnapshot snapshot, CancellationToken cancellationToken);
}
