using MoneyKeeper.Domain.Entities;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Application.Common.Interfaces;

public interface ICategoryRepository
{
    Task<IReadOnlyCollection<Category>> ListForUserAsync(Guid userId, CategoryType? type, CancellationToken cancellationToken);
    Task<Category?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    Task AddAsync(Category category, CancellationToken cancellationToken);
}
