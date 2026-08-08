using MoneyKeeper.Domain.Entities;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Tests.Domain;

public sealed class TransactionTests
{
    [Fact]
    public void Constructor_rejects_zero_amount()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Transaction(Guid.NewGuid(), TransactionType.Expense, 0, Guid.NewGuid(), Guid.NewGuid(), null, DateOnly.FromDateTime(DateTime.UtcNow), null, null));

        Assert.Equal("amount", exception.ParamName);
    }

    [Fact]
    public void Transfer_requires_destination_account()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Transaction(Guid.NewGuid(), TransactionType.Transfer, 100, Guid.NewGuid(), null, null, DateOnly.FromDateTime(DateTime.UtcNow), null, null));

        Assert.Equal("toAccountId", exception.ParamName);
    }
}
