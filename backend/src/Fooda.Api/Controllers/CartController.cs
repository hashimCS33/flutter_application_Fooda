using Fooda.Api.Common;
using Fooda.Api.Contracts;
using Fooda.Application.Features.Cart.Commands.AddToCart;
using Fooda.Application.Features.Cart.Commands.RemoveFromCart;
using Fooda.Application.Features.Cart.Queries.GetCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fooda.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;

    public CartController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("cart/add")]
    public async Task<IActionResult> Add([FromBody] AddToCartRequest? request, CancellationToken cancellationToken)
    {
        // A missing body, items list or item is passed on so that validation answers 422.
        var items = request?.Items?
            .Select(i => i is null ? null! : new AddToCartItem(i.ProductId, i.Quantity, i.Spicy, i.Toppings, i.SideOptions))
            .ToList() ?? [];

        await _mediator.Send(new AddToCartCommand(items), cancellationToken);

        return ApiResponse.Raw(200, "Added to cart");
    }

    [HttpGet("cart")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCartQuery(), cancellationToken);

        return ApiResponse.Raw(200, "CART LOADED", result);
    }

    [HttpDelete("cart/remove/{id:int}")]
    public async Task<IActionResult> Remove(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new RemoveFromCartCommand(id), cancellationToken);

        return ApiResponse.Success(message: "Item removed from cart.");
    }
}
