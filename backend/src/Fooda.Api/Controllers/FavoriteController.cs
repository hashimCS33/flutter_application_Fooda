using Fooda.Api.Common;
using Fooda.Api.Contracts;
using Fooda.Application.Features.Favorites.Commands.ToggleFavorite;
using Fooda.Application.Features.Favorites.Queries.GetFavorites;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fooda.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class FavoriteController : ControllerBase
{
    private readonly IMediator _mediator;

    public FavoriteController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("toggle-favorite")]
    public async Task<IActionResult> Toggle([FromBody] ToggleFavoriteRequest? request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ToggleFavoriteCommand(request?.ProductId ?? 0), cancellationToken);

        return ApiResponse.Success(
            message: result.Favorited ? "Added to favorites." : "Removed from favorites.");
    }

    [HttpGet("favorites")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetFavoritesQuery(), cancellationToken);

        return ApiResponse.Success(result, "Favorites fetched successfully.");
    }
}
