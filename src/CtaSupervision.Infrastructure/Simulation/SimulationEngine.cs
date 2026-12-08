using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CtaSupervision.Infrastructure.Simulation;

/// <summary>
/// Fait tourner l'automate simulé en tâche de fond, à son propre rythme,
/// comme le ferait un automate réel indépendamment de la supervision.
/// </summary>
public sealed class SimulationEngine(
    SimulatedAirHandlingUnit unit,
    IOptions<SimulationOptions> options,
    TimeProvider timeProvider) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Value.TickInterval, timeProvider);

        do
        {
            unit.Step(timeProvider.GetLocalNow());
        }
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false));
    }
}
