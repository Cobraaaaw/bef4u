using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Common;

namespace CtaSupervision.Application.Security;

/// <summary>Données saisies pour créer un compte.</summary>
public sealed record NewUser(string UserName, string DisplayName, string Role, string Password);

public interface IUserService
{
    /// <summary>Retourne le compte si les identifiants sont valides, sinon <c>null</c>.</summary>
    Task<UserAccount?> AuthenticateAsync(string userName, string password, CancellationToken cancellationToken);

    Task<OperationResult> CreateAsync(NewUser user, CancellationToken cancellationToken);

    Task<OperationResult> DeleteAsync(long id, string currentUserName, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserAccount>> GetAllAsync(CancellationToken cancellationToken);
}

public sealed class UserService(IUserAccountRepository repository, IPasswordHasher passwordHasher) : IUserService
{
    public const int MinimumPasswordLength = 8;
    public const int MaximumNameLength = 100;

    public async Task<UserAccount?> AuthenticateAsync(string userName, string password, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        var account = await repository.FindByUserNameAsync(Normalize(userName), cancellationToken).ConfigureAwait(false);
        return account is not null && passwordHasher.Verify(account.PasswordHash, password) ? account : null;
    }

    public async Task<OperationResult> CreateAsync(NewUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);

        var validation = Validate(user);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        var userName = Normalize(user.UserName);
        if (await repository.FindByUserNameAsync(userName, cancellationToken).ConfigureAwait(false) is not null)
        {
            return OperationResult.Failure($"L'identifiant « {userName} » est déjà utilisé.");
        }

        var account = new UserAccount(0, userName, user.DisplayName.Trim(), user.Role, passwordHasher.Hash(user.Password));
        await repository.AddAsync(account, cancellationToken).ConfigureAwait(false);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(long id, string currentUserName, CancellationToken cancellationToken)
    {
        var accounts = await repository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        var target = accounts.FirstOrDefault(account => account.Id == id);

        if (target is null)
        {
            return OperationResult.Failure("Ce compte n'existe pas.");
        }

        if (string.Equals(target.UserName, Normalize(currentUserName), StringComparison.Ordinal))
        {
            return OperationResult.Failure("Vous ne pouvez pas supprimer votre propre compte.");
        }

        if (target.Role == Roles.Administrator && accounts.Count(account => account.Role == Roles.Administrator) == 1)
        {
            return OperationResult.Failure("Impossible de supprimer le dernier administrateur.");
        }

        await repository.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
        return OperationResult.Success();
    }

    public Task<IReadOnlyList<UserAccount>> GetAllAsync(CancellationToken cancellationToken) =>
        repository.GetAllAsync(cancellationToken);

    /// <summary>Les identifiants sont insensibles à la casse : on les stocke en minuscules.</summary>
    public static string Normalize(string userName) => userName.Trim().ToLowerInvariant();

    private static OperationResult Validate(NewUser user)
    {
        if (string.IsNullOrWhiteSpace(user.UserName) || user.UserName.Trim().Length > MaximumNameLength)
        {
            return OperationResult.Failure($"L'identifiant est obligatoire ({MaximumNameLength} caractères maximum).");
        }

        if (string.IsNullOrWhiteSpace(user.DisplayName) || user.DisplayName.Trim().Length > MaximumNameLength)
        {
            return OperationResult.Failure($"Le nom affiché est obligatoire ({MaximumNameLength} caractères maximum).");
        }

        if (!Roles.IsKnown(user.Role))
        {
            return OperationResult.Failure("Le rôle choisi n'existe pas.");
        }

        if (string.IsNullOrEmpty(user.Password) || user.Password.Length < MinimumPasswordLength)
        {
            return OperationResult.Failure($"Le mot de passe doit contenir au moins {MinimumPasswordLength} caractères.");
        }

        return OperationResult.Success();
    }
}
