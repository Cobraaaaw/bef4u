using CtaSupervision.Application.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace CtaSupervision.Web.Security;

/// <summary>Politiques d'autorisation de la supervision.</summary>
public static class Policies
{
    /// <summary>Modifier l'installation : consignes, planning, acquittement des alarmes.</summary>
    public const string CanOperate = nameof(CanOperate);

    /// <summary>Administrer : utilisateurs et simulateur.</summary>
    public const string CanAdminister = nameof(CanAdminister);

    /// <summary>
    /// Authentification par cookie ; toute page exige un utilisateur connecté,
    /// sauf celles explicitement marquées <see cref="AllowAnonymousAttribute"/>.
    /// </summary>
    public static IServiceCollection AddSupervisionSecurity(this IServiceCollection services)
    {
        services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Strict;

                // Les appels programmatiques (API, SignalR) reçoivent un code HTTP, pas une page HTML.
                options.Events.OnRedirectToLogin = context => RespondOrRedirect(context, StatusCodes.Status401Unauthorized);
                options.Events.OnRedirectToAccessDenied = context => RespondOrRedirect(context, StatusCodes.Status403Forbidden);
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(CanOperate, policy => policy.RequireRole(Roles.Operator, Roles.Administrator))
            .AddPolicy(CanAdminister, policy => policy.RequireRole(Roles.Administrator));

        return services;
    }

    private static Task RespondOrRedirect(RedirectContext<CookieAuthenticationOptions> context, int statusCode)
    {
        var path = context.Request.Path;
        if (path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/hubs", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = statusCode;
        }
        else
        {
            context.Response.Redirect(context.RedirectUri);
        }

        return Task.CompletedTask;
    }
}
