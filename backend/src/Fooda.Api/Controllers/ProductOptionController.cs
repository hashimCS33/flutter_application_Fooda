using Fooda.Api.Common;
using Fooda.Application.Features.ProductOptions.Queries.GetSideOptions;
using Fooda.Application.Features.ProductOptions.Queries.GetToppings;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fooda.Api.Controllers;

[ApiController]
[Route("api")]
public class ProductOptionController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductOptionController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("toppings")]
    [AllowAnonymous]
    public async Task<IActionResult> Toppings(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetToppingsQuery(), cancellationToken);

        return ApiResponse.Success(result, "Toppings fetched successfully.");
    }

    [HttpGet("side-options")]
    [AllowAnonymous]
    public async Task<IActionResult> SideOptions(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSideOptionsQuery(), cancellationToken);

        return ApiResponse.Success(result, "Side options fetched successfully.");
    }
}
