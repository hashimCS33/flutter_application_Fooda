using Fooda.Api.Common;
using Fooda.Api.Contracts;
using Fooda.Application.Features.Orders.Commands.CreateOrder;
using Fooda.Application.Features.Orders.Queries.GetOrderById;
using Fooda.Application.Features.Orders.Queries.GetOrders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fooda.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("orders")]
    public async Task<IActionResult> Store([FromBody] CreateOrderRequest? request, CancellationToken cancellationToken)
    {
        // A missing body, items list or item is passed on so that validation answers 422.
        var items = request?.Items?
            .Select(i => i is null ? null! : new CreateOrderItem(i.ProductId, i.Quantity, i.Spicy, i.Toppings, i.SideOptions))
            .ToList() ?? [];

        var result = await _mediator.Send(new CreateOrderCommand(items), cancellationToken);

        return ApiResponse.Success(result, "Order placed successfully.", StatusCodes.Status201Created);
    }

    [HttpGet("orders")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrdersQuery(), cancellationToken);

        return ApiResponse.Success(result, "Orders fetched successfully.");
    }

    [HttpGet("orders/{id:int}")]
    public async Task<IActionResult> Show(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(id), cancellationToken);

        return ApiResponse.Success(result, "Order fetched successfully.");
    }
}
