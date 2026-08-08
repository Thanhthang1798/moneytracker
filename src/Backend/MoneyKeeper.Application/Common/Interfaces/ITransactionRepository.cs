using MoneyKeeper.Application.Common.Models;
using MoneyKeeper.Domain.Entities;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Application.Common.Interfaces;

public interface ITransactionRepository
{
    Task<PagedResult<Transaction>> ListByUserAsync(Guid userId, int page, int pageSize, DateOnly? from, DateOnly? to, Guid? accountId, Guid? categoryId, TransactionType? type, string? keyword, CancellationToken cancellationToken);
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken);
}
