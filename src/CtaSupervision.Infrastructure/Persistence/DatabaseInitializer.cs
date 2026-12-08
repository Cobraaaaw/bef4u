using Microsoft.Extensions.DependencyInjection;

namespace CtaSupervision.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    /// <summary>
    /// Crée le schéma s'il n'existe pas. Suffisant pour une base SQLite de démonstration ;
    /// en production, on utiliserait les migrations EF Core.
    /// </summary>
    public static async Task InitializeSupervisionDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var scope = services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var context = scope.ServiceProvider.GetRequiredService<SupervisionDbContext>();
            await context.Database.EnsureCreatedAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
