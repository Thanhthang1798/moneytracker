using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Application.Features.Categories.Models;

public sealed record CategoryDto(Guid Id, string Name, CategoryType Type, Guid? ParentId, string Icon, string Color, bool IsSystem);
