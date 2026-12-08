namespace CtaSupervision.Infrastructure.Configuration;

public enum DatabaseProvider
{
    Sqlite,
}

/// <summary>Section « Database » de la configuration.</summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public DatabaseProvider Provider { get; set; } = DatabaseProvider.Sqlite;
}
