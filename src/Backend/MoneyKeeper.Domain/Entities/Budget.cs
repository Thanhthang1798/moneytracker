using MoneyKeeper.Domain.Common;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Domain.Entities;

public sealed class Budget : AuditableEntity
{
    private Budget()
    {
    }

    public Budget(Guid userId, Guid categoryId, decimal amount, BudgetPeriod period, int year, int? month)
    {
        UserId = userId;
        CategoryId = categoryId;
        Amount = amount;
        Period = period;
        Year = year;
        Month = month;
    }

    public Guid UserId { get; private set; }
    public Guid CategoryId { get; private set; }
    public decimal Amount { get; private set; }
    public BudgetPeriod Period { get; private set; }
    public int Year { get; private set; }
    public int? Month { get; private set; }
}
