using CtaSupervision.Domain.Common;
using CtaSupervision.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CtaSupervision.Web.Pages;

/// <summary>
/// Base des pages qui modifient l'installation : droits de l'utilisateur,
/// vérification d'autorisation des actions et message de retour conservé
/// après redirection (modèle Post/Redirect/Get).
/// </summary>
public abstract class SupervisionPageModel : PageModel
{
    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public bool StatusIsError { get; set; }

    /// <summary>L'utilisateur peut modifier l'installation (consignes, alarmes, planning).</summary>
    public bool CanOperate { get; private set; }

    public override async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(next);

        CanOperate = await IsAuthorizedAsync(Policies.CanOperate);
        await next();
    }

    /// <summary>
    /// Exécute une action réservée à une politique : refus si l'utilisateur n'y a pas droit,
    /// sinon redirection avec le résultat de l'action.
    /// </summary>
    protected async Task<IActionResult> ExecuteAuthorizedAsync(
        string policy,
        Func<Task<OperationResult>> action,
        string successMessage)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (!await IsAuthorizedAsync(policy))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return RedirectWithStatus(OperationResult.Failure("La valeur saisie n'est pas valide."), successMessage);
        }

        return RedirectWithStatus(await action(), successMessage);
    }

    protected IActionResult RedirectWithStatus(OperationResult result, string successMessage)
    {
        ArgumentNullException.ThrowIfNull(result);

        StatusIsError = !result.IsSuccess;
        StatusMessage = result.IsSuccess ? successMessage : result.Error;
        return RedirectToPage();
    }

    private async Task<bool> IsAuthorizedAsync(string policy)
    {
        var authorization = HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();
        return (await authorization.AuthorizeAsync(User, policy)).Succeeded;
    }
}
