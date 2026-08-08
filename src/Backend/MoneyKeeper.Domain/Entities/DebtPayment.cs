using MoneyKeeper.Domain.Common;

namespace MoneyKeeper.Domain.Entities;

public sealed class DebtPayment : AuditableEntity
{
    private DebtPayment()
    {
    }

    public DebtPayment(Guid debtId, decimal amount, DateOnly paymentDate, string? note)
    {
        DebtId = debtId;
        Amount = amount;
        PaymentDate = paymentDate;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
    }

    public Guid DebtId { get; private set; }
    public decimal Amount { get; private set; }
    public DateOnly PaymentDate { get; private set; }
    public string? Note { get; private set; }
}
