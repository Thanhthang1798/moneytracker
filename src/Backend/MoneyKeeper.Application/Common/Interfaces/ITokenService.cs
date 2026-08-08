using MoneyKeeper.Application.Features.Auth.Models;
using MoneyKeeper.Domain.Entities;

namespace MoneyKeeper.Application.Common.Interfaces;

public interface ITokenService
{
    TokenPair CreateTokenPair(User user, string role);
}
