using MediatR;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Application.Features.Accounts.Models;

namespace MoneyKeeper.Application.Features.Accounts.Queries;

public sealed record ListAccountsQuery(Guid UserId) : IRequest<IReadOnlyCollection<AccountDto>>;

public sealed class ListAccountsQueryHandler(IAccountRepository accounts) : IRequestHandler<ListAccountsQuery, IReadOnlyCollection<AccountDto>>
{
    public async Task<IReadOnlyCollection<AccountDto>> Handle(ListAccountsQuery request, CancellationToken cancellationToken)
    {
        var items = await accounts.ListByUserAsync(request.UserId, cancellationToken);
        return items
            .Select(account => new AccountDto(account.Id, account.Name, account.Type, account.Currency, account.Balance, account.InitialBalance, account.Color, account.Icon, account.IsActive))
            .ToArray();
    }
}
