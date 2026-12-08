using System.ComponentModel.DataAnnotations;
using CtaSupervision.Application.Security;
using CtaSupervision.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CtaSupervision.Web.Pages.Account;

[AllowAnonymous]
public sealed class LoginModel(IUserService userService) : PageModel
{
    public sealed class Credentials
    {
        [Required(ErrorMessage = "L'identifiant est obligatoire.")]
        [Display(Name = "Identifiant")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = string.Empty;
    }

    [BindProperty]
    public Credentials Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var account = await userService.AuthenticateAsync(Input.UserName, Input.Password, cancellationToken);
        if (account is null)
        {
            // Message volontairement vague : ne pas révéler si l'identifiant existe.
            ModelState.AddModelError(string.Empty, "Identifiant ou mot de passe incorrect.");
            return Page();
        }

        await HttpContext.SignInAsync(UserPrincipalFactory.Create(account));
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : Url.Content("~/"));
    }
}
