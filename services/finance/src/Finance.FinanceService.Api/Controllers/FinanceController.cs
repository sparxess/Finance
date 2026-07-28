using Finance.FinanceService.Api.Requests;
using Finance.FinanceService.Application.Currencies.Queries;
using Finance.FinanceService.Application.Favorites.Commands;
using Finance.FinanceService.Application.Favorites.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Finance.FinanceService.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/finance")]
public class FinanceController(IMediator mediator) : ControllerBase
{
    [HttpGet("currencies")]
    public async Task<IActionResult> GetAllCurrenciesAsync(CancellationToken cancellationToken = default)
    {
        var query = new GetAllCurrenciesQuery();
        var result = await mediator.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("favorites")]
    public async Task<IActionResult> GetFavoritesAsync(CancellationToken cancellationToken = default)
    {
        var query = new GetFavoritesByUserQuery
        {
            UserId = GetUserId()
        };
        var result = await mediator.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpPost("favorite")]
    public async Task<IActionResult> AddFavoriteAsync(
        AddFavoriteRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new AddFavoriteCommand
        {
            UserId = GetUserId(),
            CurrencyId = request.CurrencyId
        };
        await mediator.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpDelete("favorite/{currencyId:int}")]
    public async Task<IActionResult> RemoveFavoriteAsync(
        int currencyId,
        CancellationToken cancellationToken = default)
    {
        var command = new RemoveFavoriteCommand
        {
            UserId = GetUserId(),
            CurrencyId = currencyId
        };
        await mediator.Send(command, cancellationToken);

        return NoContent();
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
