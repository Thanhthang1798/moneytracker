using MoneyKeeper.Domain.Common;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Domain.Entities;

public sealed class Category : AuditableEntity
{
    private Category()
    {
    }

    public Category(Guid? userId, string name, CategoryType type, Guid? parentId, string icon, string color, bool isSystem = false)
    {
        UserId = userId;
        Name = name.Trim();
        Type = type;
        ParentId = parentId;
        Icon = icon;
        Color = color;
        IsSystem = isSystem;
    }

    public Guid? UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public CategoryType Type { get; private set; }
    public Guid? ParentId { get; private set; }
    public string Icon { get; private set; } = "tag";
    public string Color { get; private set; } = "#64748b";
    public bool IsSystem { get; private set; }

    public void Update(string name, Guid? parentId, string icon, string color)
    {
        Name = name.Trim();
        ParentId = parentId;
        Icon = icon;
        Color = color;
        MarkUpdated();
    }
}
