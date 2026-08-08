using Microsoft.EntityFrameworkCore;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Domain.Entities;

namespace MoneyKeeper.Infrastructure.Persistence.Repositories;

public sealed class AccountRepository(MoneyKeeperDbContext dbContext) : IAccountRepository
{
    public async Task<IReadOnlyCollection<Account>> ListByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await dbContext.Accounts
            .AsNoTracking()
            .Where(account => account.UserId == userId && account.IsActive)
            .OrderBy(account => account.Name)
            .ToArrayAsync(cancellationToken);

    public Task<Account?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken) =>
        dbContext.Accounts.FirstOrDefaultAsync(account => account.Id == id && account.UserId == userId && account.IsActive, cancellationToken);

    public Task AddAsync(Account account, CancellationToken cancellationToken) =>
        dbContext.Accounts.AddAsync(account, cancellationToken).AsTask();
}
