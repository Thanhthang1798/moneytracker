using MoneyKeeper.Domain.Common;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Domain.Entities;

public sealed class Transaction : AuditableEntity
{
    private Transaction()
    {
    }

    public Transaction(Guid userId, TransactionType type, decimal amount, Guid accountId, Guid? categoryId, Guid? toAccountId, DateOnly date, string? note, string? attachmentUrl)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Transaction amount must be greater than zero.");
        }

        if (type == TransactionType.Transfer && toAccountId is null)
        {
            throw new ArgumentException("Transfer transactions require a destination account.", nameof(toAccountId));
        }

        UserId = userId;
        Type = type;
        Amount = amount;
        AccountId = accountId;
        CategoryId = categoryId;
        ToAccountId = toAccountId;
        Date = date;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        AttachmentUrl = string.IsNullOrWhiteSpace(attachmentUrl) ? null : attachmentUrl.Trim();
    }

    public Guid UserId { get; private set; }
    public TransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public Guid? CategoryId { get; private set; }
    public Guid AccountId { get; private set; }
    public Guid? ToAccountId { get; private set; }
    public DateOnly Date { get; private set; }
    public string? Note { get; private set; }
    public string? AttachmentUrl { get; private set; }
    public bool IsRecurring { get; private set; }
}
