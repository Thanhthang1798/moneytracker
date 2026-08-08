using FluentValidation;
using MediatR;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Application.Common.Security;
using MoneyKeeper.Application.Features.Auth.Models;
using MoneyKeeper.Domain.Entities;

namespace MoneyKeeper.Application.Features.Auth.Commands;

public sealed record RegisterCommand(string Email, string Password, string FullName, string? PhoneNumber, string? IpAddress) : IRequest<AuthResponse>;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.PhoneNumber).MaximumLength(32);
    }
}

public sealed class RegisterCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IUnitOfWork unitOfWork) : IRequestHandler<RegisterCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = User.NormalizeEmail(request.Email);
        if (await users.EmailExistsAsync(normalizedEmail, cancellationToken))
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        var user = new User(normalizedEmail, passwordHasher.Hash(request.Password), request.FullName, request.PhoneNumber);
        var tokens = tokenService.CreateTokenPair(user, RoleNames.User);
        user.AddRefreshToken(passwordHasher.HashToken(tokens.RefreshToken), tokens.RefreshTokenExpiresAt, request.IpAddress);

        await users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse(user.Id, user.Email, user.FullName, tokens.AccessToken, tokens.RefreshToken, tokens.AccessTokenExpiresAt);
    }
}
