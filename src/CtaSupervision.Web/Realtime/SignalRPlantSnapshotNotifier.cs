using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using Microsoft.AspNetCore.SignalR;

namespace CtaSupervision.Web.Realtime;

public sealed class SignalRPlantSnapshotNotifier(
    IHubContext<PlantHub> hubContext,
    PlantSnapshotDtoMapper mapper) : IPlantSnapshotNotifier
{
    public Task PublishAsync(PlantSnapshot snapshot, CancellationToken cancellationToken) =>
        hubContext.Clients.All.SendAsync(PlantHub.SnapshotMethod, mapper.ToDto(snapshot), cancellationToken);
}
