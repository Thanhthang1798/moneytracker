using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoneyKeeper.Api.Extensions;
using MoneyKeeper.Application.Features.Accounts.Commands;
using MoneyKeeper.Application.Features.Accounts.Models;
using MoneyKeeper.Application.Features.Accounts.Queries;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/accounts")]
public sealed class AccountsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<AccountDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<AccountDto>>> List(CancellationToken cancellationToken)
    {
        var accounts = await sender.Send(new ListAccountsQuery(User.GetUserId()), cancellationToken);
        return Ok(accounts);
    }

    [HttpPost]
    [ProducesResponseType<AccountDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<AccountDto>> Create(CreateAccountRequest request, CancellationToken cancellationToken)
    {
        var account = await sender.Send(new CreateAccountCommand(User.GetUserId(), request.Name, request.Type, request.Currency, request.InitialBalance, request.Color, request.Icon), cancellationToken);
        return CreatedAtAction(nameof(List), new { id = account.Id }, account);
    }
}

public sealed record CreateAccountRequest(string Name, AccountType Type, string Currency, decimal InitialBalance, string Color, string Icon);
