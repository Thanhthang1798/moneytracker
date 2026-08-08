using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoneyKeeper.Api.Extensions;
using MoneyKeeper.Application.Common.Models;
using MoneyKeeper.Application.Features.Transactions.Commands;
using MoneyKeeper.Application.Features.Transactions.Models;
using MoneyKeeper.Application.Features.Transactions.Queries;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/transactions")]
public sealed class TransactionsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<TransactionDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<TransactionDto>>> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery] Guid? accountId = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] TransactionType? type = null,
        [FromQuery] string? keyword = null,
        CancellationToken cancellationToken = default)
    {
        var transactions = await sender.Send(new ListTransactionsQuery(User.GetUserId(), page, pageSize, from, to, accountId, categoryId, type, keyword), cancellationToken);
        return Ok(transactions);
    }

    [HttpPost]
    [ProducesResponseType<TransactionDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<TransactionDto>> Create(CreateTransactionRequest request, CancellationToken cancellationToken)
    {
        var transaction = await sender.Send(new CreateTransactionCommand(User.GetUserId(), request.Type, request.Amount, request.AccountId, request.ToAccountId, request.CategoryId, request.Date, request.Note, request.AttachmentUrl), cancellationToken);
        return CreatedAtAction(nameof(List), new { id = transaction.Id }, transaction);
    }
}

public sealed record CreateTransactionRequest(TransactionType Type, decimal Amount, Guid AccountId, Guid? ToAccountId, Guid? CategoryId, DateOnly Date, string? Note, string? AttachmentUrl);
