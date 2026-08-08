using MediatR;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Application.Features.Users.Models;

namespace MoneyKeeper.Application.Features.Users.Queries;

public sealed record GetProfileQuery(Guid UserId) : IRequest<UserProfileDto>;

public sealed class GetProfileQueryHandler(IUserRepository users) : IRequestHandler<GetProfileQuery, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new KeyNotFoundException("User was not found.");

        return new UserProfileDto(user.Id, user.Email, user.FullName, user.PhoneNumber, user.AvatarUrl, user.IsEmailVerified, user.IsTwoFactorEnabled);
    }
}
