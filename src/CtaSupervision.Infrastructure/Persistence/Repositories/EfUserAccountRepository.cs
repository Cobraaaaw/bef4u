using System.Linq.Expressions;
using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Infrastructure.Persistence.Records;
using Microsoft.EntityFrameworkCore;

namespace CtaSupervision.Infrastructure.Persistence.Repositories;

internal sealed class EfUserAccountRepository(SupervisionDbContext context) : IUserAccountRepository
{
    private static readonly Expression<Func<UserAccountRecord, UserAccount>> ToModel = record =>
        new UserAccount(record.Id, record.UserName, record.DisplayName, record.Role, record.PasswordHash);

    public async Task<UserAccount?> FindByUserNameAsync(string userName, CancellationToken cancellationToken) =>
        await context.Users
            .AsNoTracking()
            .Where(record => record.UserName == userName)
            .Select(ToModel)
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

    public async Task<IReadOnlyList<UserAccount>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Users
            .AsNoTracking()
            .OrderBy(record => record.UserName)
            .Select(ToModel)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    public async Task AddAsync(UserAccount account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);

        context.Users.Add(new UserAccountRecord
        {
            UserName = account.UserName,
            DisplayName = account.DisplayName,
            Role = account.Role,
            PasswordHash = account.PasswordHash,
        });

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken) =>
        await context.Users
            .Where(record => record.Id == id)
            .ExecuteDeleteAsync(cancellationToken)
            .ConfigureAwait(false) > 0;
}
