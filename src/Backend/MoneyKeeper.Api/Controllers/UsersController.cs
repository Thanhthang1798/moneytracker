using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoneyKeeper.Api.Extensions;
using MoneyKeeper.Application.Features.Users.Models;
using MoneyKeeper.Application.Features.Users.Queries;

namespace MoneyKeeper.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController(ISender sender) : ControllerBase
{
    [HttpGet("profile")]
    [ProducesResponseType<UserProfileDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<UserProfileDto>> GetProfile(CancellationToken cancellationToken)
    {
        var profile = await sender.Send(new GetProfileQuery(User.GetUserId()), cancellationToken);
        return Ok(profile);
    }
}
