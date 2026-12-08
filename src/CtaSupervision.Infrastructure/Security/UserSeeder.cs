using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CtaSupervision.Infrastructure.Security;

public static class UserSeeder
{
    /// <summary>Crée les comptes de démarrage absents. Les comptes existants ne sont jamais modifiés.</summary>
    public static async Task SeedSupervisionUsersAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var scope = services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var provider = scope.ServiceProvider;
            var seeds = provider.GetRequiredService<IOptions<UserSeedingOptions>>().Value.SeedUsers;
            var repository = provider.GetRequiredService<IUserAccountRepository>();
            var userService = provider.GetRequiredService<IUserService>();

            foreach (var seed in seeds)
            {
                var existing = await repository
                    .FindByUserNameAsync(UserService.Normalize(seed.UserName), cancellationToken)
                    .ConfigureAwait(false);
                if (existing is not null)
                {
                    continue;
                }

                var result = await userService
                    .CreateAsync(new NewUser(seed.UserName, seed.DisplayName, seed.Role, seed.Password), cancellationToken)
                    .ConfigureAwait(false);
                if (!result.IsSuccess)
                {
                    throw new InvalidOperationException($"Compte de démarrage « {seed.UserName} » invalide : {result.Error}");
                }
            }
        }
    }
}
