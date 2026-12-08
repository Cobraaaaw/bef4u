using Microsoft.EntityFrameworkCore;

namespace CtaSupervision.Tests.Infrastructure;

[TestFixture]
public sealed class MigrationTests
{
    [Test]
    public void Les_migrations_sont_a_jour_avec_le_modele()
    {
        using var database = new SqliteTestDatabase();
        using var context = database.CreateContext();

        // Échoue si une entité a changé sans qu'une migration ait été ajoutée.
        Assert.That(context.Database.HasPendingModelChanges(), Is.False,
            "Ajoutez une migration : dotnet ef migrations add <Nom> --project src/CtaSupervision.Infrastructure --startup-project src/CtaSupervision.Web --output-dir Persistence/Migrations");
    }
}
