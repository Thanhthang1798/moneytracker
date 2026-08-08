using MoneyKeeper.Domain.Common;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Domain.Entities;

public sealed class Account : AuditableEntity
{
    private Account()
    {
    }

    public Account(Guid userId, string name, AccountType type, string currency, decimal initialBalance, string color, string icon)
    {
        UserId = userId;
        Name = name.Trim();
        Type = type;
        Currency = currency.Trim().ToUpperInvariant();
        InitialBalance = initialBalance;
        Balance = initialBalance;
        Color = color;
        Icon = icon;
    }

    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public AccountType Type { get; private set; }
    public string Currency { get; private set; } = "VND";
    public decimal Balance { get; private set; }
    public decimal InitialBalance { get; private set; }
    public string Color { get; private set; } = "#2563eb";
    public string Icon { get; private set; } = "wallet";
    public bool IsActive { get; private set; } = true;

    public void Update(string name, AccountType type, string color, string icon)
    {
        Name = name.Trim();
        Type = type;
        Color = color;
        Icon = icon;
        MarkUpdated();
    }

    public void Apply(decimal delta)
    {
        Balance += delta;
        MarkUpdated();
    }

    public void Archive()
    {
        IsActive = false;
        MarkUpdated();
    }
}
