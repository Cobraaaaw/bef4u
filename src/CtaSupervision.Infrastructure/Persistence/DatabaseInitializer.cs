using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CtaSupervision.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    /// <summary>
    /// Applique les migrations EF Core en attente : crée la base au premier lancement,
    /// puis la fait évoluer sans perte de données à chaque nouvelle version.
    /// </summary>
    public static async Task InitializeSupervisionDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var scope = services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var context = scope.ServiceProvider.GetRequiredService<SupervisionDbContext>();
            await context.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
