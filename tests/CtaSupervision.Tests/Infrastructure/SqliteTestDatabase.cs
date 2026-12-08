using CtaSupervision.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CtaSupervision.Tests.Infrastructure;

/// <summary>
/// Base SQLite en mémoire, vivante tant que la connexion reste ouverte.
/// Le schéma est créé par les migrations, ce qui les teste au passage.
/// </summary>
internal sealed class SqliteTestDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public SqliteTestDatabase()
    {
        _connection.Open();
        using var context = CreateContext();
        context.Database.Migrate();
    }

    public SupervisionDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<SupervisionDbContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}
