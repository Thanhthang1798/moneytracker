using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Application.Features.Accounts.Models;

public sealed record AccountDto(Guid Id, string Name, AccountType Type, string Currency, decimal Balance, decimal InitialBalance, string Color, string Icon, bool IsActive);
