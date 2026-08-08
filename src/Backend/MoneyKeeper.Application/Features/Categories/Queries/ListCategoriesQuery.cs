using MediatR;
using MoneyKeeper.Application.Common.Interfaces;
using MoneyKeeper.Application.Features.Categories.Models;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Application.Features.Categories.Queries;

public sealed record ListCategoriesQuery(Guid UserId, CategoryType? Type) : IRequest<IReadOnlyCollection<CategoryDto>>;

public sealed class ListCategoriesQueryHandler(ICategoryRepository categories) : IRequestHandler<ListCategoriesQuery, IReadOnlyCollection<CategoryDto>>
{
    public async Task<IReadOnlyCollection<CategoryDto>> Handle(ListCategoriesQuery request, CancellationToken cancellationToken)
    {
        var items = await categories.ListForUserAsync(request.UserId, request.Type, cancellationToken);
        return items
            .Select(category => new CategoryDto(category.Id, category.Name, category.Type, category.ParentId, category.Icon, category.Color, category.IsSystem))
            .ToArray();
    }
}
