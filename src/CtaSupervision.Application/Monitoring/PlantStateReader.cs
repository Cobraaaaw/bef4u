using CtaSupervision.Application.Abstractions;
using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Application.Monitoring;

/// <summary>
/// Lit l'automate et produit un état enrichi des valeurs calculées.
/// En cas d'échec, retourne le dernier état connu marqué comme périmé.
/// </summary>
public sealed class PlantStateReader(
    IPlantDriver driver,
    ComputedPointsCalculator calculator,
    IPlantSnapshotStore store,
    TimeProvider timeProvider)
{
    public async Task<PlantState> ReadAsync(CancellationToken cancellationToken)
    {
        try
        {
            var values = await driver.ReadAllAsync(cancellationToken).ConfigureAwait(false);
            var state = new PlantState(timeProvider.GetUtcNow(), values, isCommunicationOk: true);
            return calculator.Enrich(state);
        }
        catch (PlantCommunicationException)
        {
            return store.Current.State.AsStale();
        }
    }
}
