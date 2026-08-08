using FluentValidation;
using MediatR;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Application.Common.Security;
using MoneyKeeper.Application.Features.Auth.Models;
using MoneyKeeper.Domain.Entities;

namespace MoneyKeeper.Application.Features.Auth.Commands;

public sealed record LoginCommand(string Email, string Password, string? IpAddress) : IRequest<AuthResponse>;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(128);
    }
}

public sealed class LoginCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IUnitOfWork unitOfWork) : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByEmailAsync(User.NormalizeEmail(request.Email), cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var tokens = tokenService.CreateTokenPair(user, RoleNames.User);
        var refreshToken = user.AddRefreshToken(passwordHasher.HashToken(tokens.RefreshToken), tokens.RefreshTokenExpiresAt, request.IpAddress);
        await users.AddRefreshTokenAsync(refreshToken, cancellationToken);

        user.MarkUpdated();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse(user.Id, user.Email, user.FullName, tokens.AccessToken, tokens.RefreshToken, tokens.AccessTokenExpiresAt);
    }
}
