using CtaSupervision.Application.Models;

namespace CtaSupervision.Application.Abstractions;

public interface IUserAccountRepository
{
    Task<UserAccount?> FindByUserNameAsync(string userName, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserAccount>> GetAllAsync(CancellationToken cancellationToken);

    Task AddAsync(UserAccount account, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
}
