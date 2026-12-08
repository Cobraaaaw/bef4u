using CtaSupervision.Application.Abstractions;
using Microsoft.AspNetCore.SignalR;

namespace CtaSupervision.Web.Realtime;

/// <summary>Canal temps réel : le serveur pousse l'état de la CTA aux navigateurs.</summary>
public sealed class PlantHub(IPlantSnapshotStore store, PlantSnapshotDtoMapper mapper) : Hub
{
    public const string Route = "/hubs/plant";
    public const string SnapshotMethod = "snapshot";

    /// <summary>Un nouveau client reçoit immédiatement le dernier état connu.</summary>
    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync(SnapshotMethod, mapper.ToDto(store.Current)).ConfigureAwait(false);
        await base.OnConnectedAsync().ConfigureAwait(false);
    }
}
