using CtaSupervision.Application.Abstractions;

namespace CtaSupervision.Web.Security;

/// <summary>
/// Utilisateur de la requête HTTP en cours. Tant que l'authentification
/// n'est pas en place, les actions sont attribuées à un opérateur anonyme.
/// </summary>
public sealed class HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public const string AnonymousOperator = "Opérateur (non authentifié)";

    public string Name =>
        httpContextAccessor.HttpContext?.User.Identity is { IsAuthenticated: true, Name: { Length: > 0 } name }
            ? name
            : AnonymousOperator;
}
