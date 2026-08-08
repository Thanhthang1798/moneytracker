namespace MoneyKeeper.Application.Features.Users.Models;

public sealed record UserProfileDto(Guid Id, string Email, string FullName, string? PhoneNumber, string? AvatarUrl, bool IsEmailVerified, bool IsTwoFactorEnabled);
