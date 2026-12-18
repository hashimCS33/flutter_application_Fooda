using Fooda.Api.Common;
using Fooda.Application.Features.Products.Queries.GetProductById;
using Fooda.Application.Features.Products.Queries.GetProducts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fooda.Api.Controllers;

[ApiController]
[Route("api")]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("products")]
    [AllowAnonymous]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "name")] string? name,
        [FromQuery(Name = "category_id")] int? categoryId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProductsQuery(name, categoryId), cancellationToken);

        return ApiResponse.Success(result, "Products fetched successfully.");
    }

    [HttpGet("products/{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Show(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProductByIdQuery(id), cancellationToken);

        return ApiResponse.Success(result, "Product fetched successfully.");
    }
}
