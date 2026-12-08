namespace CtaSupervision.Web.Workers;

/// <summary>
/// Tâche de fond exécutée à intervalle régulier, chaque passage dans sa propre
/// portée d'injection de dépendances (les services EF Core sont « scoped »).
/// Une erreur isolée est journalisée sans arrêter la boucle.
/// </summary>
public abstract partial class PeriodicScopedWorker(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    ILogger logger) : BackgroundService
{
    protected abstract TimeSpan Interval { get; }

    /// <summary>Exécuté une fois au démarrage, avant le premier passage.</summary>
    protected virtual Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken) => Task.CompletedTask;

    protected abstract Task RunOnceAsync(IServiceProvider services, CancellationToken cancellationToken);

    protected sealed override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RunInScopeAsync(InitializeAsync, stoppingToken).ConfigureAwait(false);

        using var timer = new PeriodicTimer(Interval, timeProvider);
        do
        {
            await RunInScopeAsync(RunOnceAsync, stoppingToken).ConfigureAwait(false);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false));
    }

    private async Task RunInScopeAsync(Func<IServiceProvider, CancellationToken, Task> work, CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopeFactory.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                await work(scope.ServiceProvider, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogPassFailed(logger, GetType().Name, exception);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Échec d'un passage de la tâche de fond {Worker}.")]
    private static partial void LogPassFailed(ILogger logger, string worker, Exception exception);
}
