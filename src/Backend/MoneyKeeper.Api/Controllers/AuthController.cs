using MediatR;
using Microsoft.AspNetCore.Mvc;
using MoneyKeeper.Application.Features.Auth.Commands;
using MoneyKeeper.Application.Features.Auth.Models;

namespace MoneyKeeper.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new RegisterCommand(request.Email, request.Password, request.FullName, request.PhoneNumber, HttpContext.Connection.RemoteIpAddress?.ToString()), cancellationToken);
        return Ok(response);
    }

    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new LoginCommand(request.Email, request.Password, HttpContext.Connection.RemoteIpAddress?.ToString()), cancellationToken);
        return Ok(response);
    }

    [HttpPost("refresh")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponse>> Refresh(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new RefreshTokenCommand(request.RefreshToken, HttpContext.Connection.RemoteIpAddress?.ToString()), cancellationToken);
        return Ok(response);
    }
}

public sealed record RegisterRequest(string Email, string Password, string FullName, string? PhoneNumber);
public sealed record LoginRequest(string Email, string Password);
public sealed record RefreshTokenRequest(string RefreshToken);
