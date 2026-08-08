using MoneyKeeper.Domain.Entities;

namespace MoneyKeeper.Application.Common.Interfaces;

public interface IAccountRepository
{
    Task<IReadOnlyCollection<Account>> ListByUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<Account?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    Task AddAsync(Account account, CancellationToken cancellationToken);
}
