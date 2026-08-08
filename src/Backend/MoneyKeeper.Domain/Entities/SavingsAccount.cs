using MoneyKeeper.Domain.Common;

namespace MoneyKeeper.Domain.Entities;

public sealed class SavingsAccount : AuditableEntity
{
    private SavingsAccount()
    {
    }

    public SavingsAccount(Guid userId, string bankName, string? accountNumber, decimal principalAmount, decimal interestRate, int termMonths, DateOnly openDate, DateOnly maturityDate)
    {
        UserId = userId;
        BankName = bankName.Trim();
        AccountNumber = string.IsNullOrWhiteSpace(accountNumber) ? null : accountNumber.Trim();
        PrincipalAmount = principalAmount;
        InterestRate = interestRate;
        TermMonths = termMonths;
        OpenDate = openDate;
        MaturityDate = maturityDate;
    }

    public Guid UserId { get; private set; }
    public string BankName { get; private set; } = string.Empty;
    public string? AccountNumber { get; private set; }
    public decimal PrincipalAmount { get; private set; }
    public decimal InterestRate { get; private set; }
    public int TermMonths { get; private set; }
    public DateOnly OpenDate { get; private set; }
    public DateOnly MaturityDate { get; private set; }
    public string Status { get; private set; } = "Active";
}
