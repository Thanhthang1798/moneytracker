using Microsoft.EntityFrameworkCore;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Domain.Entities;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository(MoneyKeeperDbContext dbContext) : ICategoryRepository
{
    public async Task<IReadOnlyCollection<Category>> ListForUserAsync(Guid userId, CategoryType? type, CancellationToken cancellationToken) =>
        await dbContext.Categories
            .AsNoTracking()
            .Where(category => (category.IsSystem || category.UserId == userId) && (type == null || category.Type == type))
            .OrderBy(category => category.Type)
            .ThenBy(category => category.Name)
            .ToArrayAsync(cancellationToken);

    public Task<Category?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken) =>
        dbContext.Categories.FirstOrDefaultAsync(category => category.Id == id && (category.IsSystem || category.UserId == userId), cancellationToken);

    public Task AddAsync(Category category, CancellationToken cancellationToken) =>
        dbContext.Categories.AddAsync(category, cancellationToken).AsTask();
}
