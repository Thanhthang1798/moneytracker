using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoneyKeeper.Api.Extensions;
using MoneyKeeper.Application.Features.Categories.Commands;
using MoneyKeeper.Application.Features.Categories.Models;
using MoneyKeeper.Application.Features.Categories.Queries;
using MoneyKeeper.Domain.Enums;

namespace MoneyKeeper.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/categories")]
public sealed class CategoriesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<CategoryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<CategoryDto>>> List([FromQuery] CategoryType? type, CancellationToken cancellationToken)
    {
        var categories = await sender.Send(new ListCategoriesQuery(User.GetUserId(), type), cancellationToken);
        return Ok(categories);
    }

    [HttpPost]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CategoryDto>> Create(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await sender.Send(new CreateCategoryCommand(User.GetUserId(), request.Name, request.Type, request.ParentId, request.Icon, request.Color), cancellationToken);
        return CreatedAtAction(nameof(List), new { id = category.Id }, category);
    }
}

public sealed record CreateCategoryRequest(string Name, CategoryType Type, Guid? ParentId, string Icon, string Color);
