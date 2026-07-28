using Finance.UserService.Api.Requests;
using Finance.UserService.Application.Users.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Finance.UserService.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsync(
        RegisterUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var response = await mediator.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync(
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        var response = await mediator.Send(command, cancellationToken);
        return Ok(response);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> LogoutAsync(
        LogoutRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var logoutCommand = new LogoutCommand
        {
            UserId = userId,
            RefreshToken = request.RefreshToken
        };
        await mediator.Send(logoutCommand, cancellationToken);

        return NoContent();
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshAsync(
        RefreshRequest request,
        CancellationToken cancellationToken = default)
    {
        var refreshCommand = new RefreshCommand 
        { 
            RefreshToken = request.RefreshToken
        };
        var response = await mediator.Send(refreshCommand, cancellationToken);

        return Ok(response);
    }
}
