using Microsoft.EntityFrameworkCore;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Domain.Entities;

namespace MoneyKeeper.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(MoneyKeeperDbContext dbContext) : IUserRepository
{
    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken) =>
        dbContext.Users.AnyAsync(user => user.Email == email, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        dbContext.Users
            .Include(user => user.RefreshTokens)
            .FirstOrDefaultAsync(user => user.Email == email && !user.IsDeleted, cancellationToken);

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Users.FirstOrDefaultAsync(user => user.Id == id && !user.IsDeleted, cancellationToken);

    public Task<User?> GetByRefreshTokenHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        dbContext.Users
            .Include(user => user.RefreshTokens)
            .FirstOrDefaultAsync(
                user => !user.IsDeleted && user.RefreshTokens.Any(token => token.TokenHash == tokenHash && token.RevokedAt == null && token.ExpiresAt > DateTimeOffset.UtcNow),
                cancellationToken);

    public Task AddAsync(User user, CancellationToken cancellationToken) =>
        dbContext.Users.AddAsync(user, cancellationToken).AsTask();

    public Task AddRefreshTokenAsync(
    RefreshToken refreshToken,
    CancellationToken cancellationToken) =>
    dbContext.RefreshTokens
        .AddAsync(refreshToken, cancellationToken)
        .AsTask();
}
