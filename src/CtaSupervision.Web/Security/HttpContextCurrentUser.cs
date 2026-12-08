using CtaSupervision.Application.Abstractions;

namespace CtaSupervision.Web.Security;

/// <summary>
/// Utilisateur connecté de la requête HTTP en cours (nom affiché).
/// Hors requête (tâche de fond), les actions sont attribuées au système.
/// </summary>
public sealed class HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public const string SystemUser = "Système";

    public string Name =>
        httpContextAccessor.HttpContext?.User.Identity is { IsAuthenticated: true, Name: { Length: > 0 } name }
            ? name
            : SystemUser;
}
