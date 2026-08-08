using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Application.Features.Transactions.Models;

public sealed record TransactionDto(Guid Id, TransactionType Type, decimal Amount, Guid AccountId, Guid? ToAccountId, Guid? CategoryId, DateOnly Date, string? Note, string? AttachmentUrl);
