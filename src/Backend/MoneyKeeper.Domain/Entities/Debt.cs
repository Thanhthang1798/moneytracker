using MoneyKeeper.Domain.Common;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Domain.Entities;

public sealed class Debt : AuditableEntity
{
    private Debt()
    {
    }

    public Debt(Guid userId, DebtType type, string personName, string? personPhone, decimal amount, decimal interestRate, DateOnly? dueDate, string? note)
    {
        UserId = userId;
        Type = type;
        PersonName = personName.Trim();
        PersonPhone = string.IsNullOrWhiteSpace(personPhone) ? null : personPhone.Trim();
        Amount = amount;
        InterestRate = interestRate;
        DueDate = dueDate;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
    }

    public Guid UserId { get; private set; }
    public DebtType Type { get; private set; }
    public string PersonName { get; private set; } = string.Empty;
    public string? PersonPhone { get; private set; }
    public decimal Amount { get; private set; }
    public decimal PaidAmount { get; private set; }
    public decimal InterestRate { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public string? Note { get; private set; }
    public DebtStatus Status { get; private set; } = DebtStatus.Active;
}
