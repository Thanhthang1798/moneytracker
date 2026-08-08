using Microsoft.EntityFrameworkCore;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Application.Common.Models;
using MoneyKeeper.Domain.Entities;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Infrastructure.Persistence.Repositories;

public sealed class TransactionRepository(MoneyKeeperDbContext dbContext) : ITransactionRepository
{
    public async Task<PagedResult<Transaction>> ListByUserAsync(
        Guid userId,
        int page,
        int pageSize,
        DateOnly? from,
        DateOnly? to,
        Guid? accountId,
        Guid? categoryId,
        TransactionType? type,
        string? keyword,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Transactions.AsNoTracking().Where(transaction => transaction.UserId == userId);

        if (from.HasValue)
        {
            query = query.Where(transaction => transaction.Date >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(transaction => transaction.Date <= to.Value);
        }

        if (accountId.HasValue)
        {
            query = query.Where(transaction => transaction.AccountId == accountId.Value || transaction.ToAccountId == accountId.Value);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(transaction => transaction.CategoryId == categoryId.Value);
        }

        if (type.HasValue)
        {
            query = query.Where(transaction => transaction.Type == type.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(transaction => transaction.Note != null && transaction.Note.ToLower().Contains(keyword.Trim().ToLower()));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(transaction => transaction.Date)
            .ThenByDescending(transaction => transaction.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResult<Transaction>(items, page, pageSize, totalCount);
    }

    public Task AddAsync(Transaction transaction, CancellationToken cancellationToken) =>
        dbContext.Transactions.AddAsync(transaction, cancellationToken).AsTask();
}
