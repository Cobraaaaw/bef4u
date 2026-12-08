using CtaSupervision.Application.Models;
using CtaSupervision.Application.Security;
using CtaSupervision.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CtaSupervision.Web.Pages;

[Authorize(Policy = Policies.CanAdminister)]
public sealed class UsersModel(IUserService userService) : SupervisionPageModel
{
    public sealed class NewUserInput
    {
        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string Role { get; set; } = Roles.Viewer;

        public string Password { get; set; } = string.Empty;
    }

    public IReadOnlyList<UserAccount> Accounts { get; private set; } = [];

    [BindProperty]
    public NewUserInput Input { get; set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        Accounts = await userService.GetAllAsync(cancellationToken);

    public Task<IActionResult> OnPostCreateAsync(CancellationToken cancellationToken) =>
        ExecuteAuthorizedAsync(
            Policies.CanAdminister,
            () => userService.CreateAsync(new NewUser(Input.UserName, Input.DisplayName, Input.Role, Input.Password), cancellationToken),
            $"Compte « {Input.UserName} » créé.");

    public Task<IActionResult> OnPostDeleteAsync(long id, CancellationToken cancellationToken) =>
        ExecuteAuthorizedAsync(
            Policies.CanAdminister,
            () => userService.DeleteAsync(id, UserPrincipalFactory.UserNameOf(User), cancellationToken),
            "Compte supprimé.");
}
