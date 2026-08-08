using FluentValidation;
using MediatR;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Application.Common.Security;
using MoneyKeeper.Application.Features.Auth.Models;

namespace MoneyKeeper.Application.Features.Auth.Commands;

public sealed record RefreshTokenCommand(string RefreshToken, string? IpAddress) : IRequest<AuthResponse>;

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public sealed class RefreshTokenCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IUnitOfWork unitOfWork) : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = passwordHasher.HashToken(request.RefreshToken);
        var user = await users.GetByRefreshTokenHashAsync(tokenHash, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        var existingToken = user.RefreshTokens.FirstOrDefault(token => token.TokenHash == tokenHash && token.IsActive)
            ?? throw new UnauthorizedAccessException("Refresh token is no longer active.");

        var newTokens = tokenService.CreateTokenPair(user, RoleNames.User);
        var newRefreshTokenHash = passwordHasher.HashToken(newTokens.RefreshToken);
        existingToken.Revoke(request.IpAddress, newRefreshTokenHash);
        user.AddRefreshToken(newRefreshTokenHash, newTokens.RefreshTokenExpiresAt, request.IpAddress);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse(user.Id, user.Email, user.FullName, newTokens.AccessToken, newTokens.RefreshToken, newTokens.AccessTokenExpiresAt);
    }
}
