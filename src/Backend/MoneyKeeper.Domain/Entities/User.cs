using MoneyKeeper.Domain.Common;

namespace MoneyKeeper.Domain.Entities;

public sealed class User : AuditableEntity
{
    private readonly List<RefreshToken> _refreshTokens = [];

    private User()
    {
    }

    public User(string email, string passwordHash, string fullName, string? phoneNumber)
    {
        Email = NormalizeEmail(email);
        PasswordHash = passwordHash;
        FullName = fullName.Trim();
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
    }

    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string? AvatarUrl { get; private set; }
    public string? PhoneNumber { get; private set; }
    public bool IsEmailVerified { get; private set; }
    public bool IsTwoFactorEnabled { get; private set; }
    public bool IsDeleted { get; private set; }
    public List<RefreshToken> RefreshTokens
    => _refreshTokens;

    public void UpdateProfile(string fullName, string? phoneNumber, string? avatarUrl)
    {
        FullName = fullName.Trim();
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
        AvatarUrl = string.IsNullOrWhiteSpace(avatarUrl) ? null : avatarUrl.Trim();
        MarkUpdated();
    }

    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
        MarkUpdated();
    }

    public RefreshToken AddRefreshToken(string tokenHash, DateTimeOffset expiresAt, string? createdByIp)
    {
        var refreshToken = new RefreshToken(Id, tokenHash, expiresAt, createdByIp);
        _refreshTokens.Add(refreshToken);
        MarkUpdated();
        return refreshToken;
    }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
