namespace CtaSupervision.Infrastructure.Persistence.Records;

public sealed class UserAccountRecord
{
    public long Id { get; set; }

    public required string UserName { get; set; }

    public required string DisplayName { get; set; }

    public required string Role { get; set; }

    public required string PasswordHash { get; set; }
}
