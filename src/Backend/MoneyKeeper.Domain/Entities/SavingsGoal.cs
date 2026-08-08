using MoneyKeeper.Domain.Common;

namespace MoneyKeeper.Domain.Entities;

public sealed class SavingsGoal : AuditableEntity
{
    private SavingsGoal()
    {
    }

    public SavingsGoal(Guid userId, string name, decimal targetAmount, DateOnly? targetDate, string icon, string color)
    {
        UserId = userId;
        Name = name.Trim();
        TargetAmount = targetAmount;
        TargetDate = targetDate;
        Icon = icon;
        Color = color;
    }

    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal TargetAmount { get; private set; }
    public decimal CurrentAmount { get; private set; }
    public DateOnly? TargetDate { get; private set; }
    public string Icon { get; private set; } = "target";
    public string Color { get; private set; } = "#16a34a";
}
