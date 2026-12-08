using Microsoft.AspNetCore.Identity;

namespace CtaSupervision.Infrastructure.Security;

/// <summary>
/// Adaptateur vers le hacheur d'ASP.NET Core Identity (PBKDF2, sel aléatoire, itérations élevées).
/// </summary>
public sealed class AspNetPasswordHasher : Application.Abstractions.IPasswordHasher
{
    // Le hacheur d'Identity est générique sur le type d'utilisateur, qu'il n'utilise pas.
    private static readonly object User = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(User, password);

    public bool Verify(string passwordHash, string providedPassword) =>
        _hasher.VerifyHashedPassword(User, passwordHash, providedPassword) is not PasswordVerificationResult.Failed;
}
