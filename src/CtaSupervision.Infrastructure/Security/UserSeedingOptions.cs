using CtaSupervision.Application.Security;

namespace CtaSupervision.Infrastructure.Security;

/// <summary>Comptes créés au démarrage s'ils n'existent pas (section « Authentication »).</summary>
public sealed class UserSeedingOptions
{
    public const string SectionName = "Authentication";

    public IList<SeedUser> SeedUsers { get; } = [];
}

public sealed class SeedUser
{
    public string UserName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string Role { get; set; } = Roles.Viewer;

    public string Password { get; set; } = string.Empty;
}
