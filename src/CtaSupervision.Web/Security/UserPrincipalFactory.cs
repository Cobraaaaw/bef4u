using System.Security.Claims;
using CtaSupervision.Application.Models;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CtaSupervision.Web.Security;

/// <summary>Construit l'identité stockée dans le cookie à partir d'un compte.</summary>
public static class UserPrincipalFactory
{
    public static ClaimsPrincipal Create(UserAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);

        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, account.UserName),
            new(ClaimTypes.Name, account.DisplayName),
            new(ClaimTypes.Role, account.Role),
        ];

        return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
    }

    /// <summary>Identifiant de connexion (et non le nom affiché) de l'utilisateur.</summary>
    public static string UserNameOf(ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);
        return principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }
}
