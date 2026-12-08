using CtaSupervision.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CtaSupervision.Web.Pages;

/// <summary>
/// Base des pages qui modifient l'installation : message de retour conservé
/// après redirection (modèle Post/Redirect/Get).
/// </summary>
public abstract class SupervisionPageModel : PageModel
{
    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public bool StatusIsError { get; set; }

    protected IActionResult RedirectWithStatus(OperationResult result, string successMessage)
    {
        ArgumentNullException.ThrowIfNull(result);

        StatusIsError = !result.IsSuccess;
        StatusMessage = result.IsSuccess ? successMessage : result.Error;
        return RedirectToPage();
    }
}
