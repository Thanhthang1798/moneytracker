using MediatR;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Application.Common.Models;
using MoneyKeeper.Application.Features.Transactions.Models;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Application.Features.Transactions.Queries;

public sealed record ListTransactionsQuery(Guid UserId, int Page, int PageSize, DateOnly? From, DateOnly? To, Guid? AccountId, Guid? CategoryId, TransactionType? Type, string? Keyword) : IRequest<PagedResult<TransactionDto>>;

public sealed class ListTransactionsQueryHandler(ITransactionRepository transactions) : IRequestHandler<ListTransactionsQuery, PagedResult<TransactionDto>>
{
    public async Task<PagedResult<TransactionDto>> Handle(ListTransactionsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var result = await transactions.ListByUserAsync(request.UserId, page, pageSize, request.From, request.To, request.AccountId, request.CategoryId, request.Type, request.Keyword, cancellationToken);

        var items = result.Items
            .Select(transaction => new TransactionDto(transaction.Id, transaction.Type, transaction.Amount, transaction.AccountId, transaction.ToAccountId, transaction.CategoryId, transaction.Date, transaction.Note, transaction.AttachmentUrl))
            .ToArray();

        return new PagedResult<TransactionDto>(items, result.Page, result.PageSize, result.TotalCount);
    }
}
