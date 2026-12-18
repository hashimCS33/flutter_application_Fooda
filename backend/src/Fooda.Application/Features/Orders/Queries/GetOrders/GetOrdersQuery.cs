using MediatR;

namespace Fooda.Application.Features.Orders.Queries.GetOrders;

public record GetOrdersQuery : IRequest<List<OrderSummaryDto>>;

/// <summary>Mirrors the hand-built array from `OrderController::index` (lighter than the full
/// `OrderDetailDto`: no toppings/side options per item, no order status transitions).</summary>
public record OrderSummaryDto(int Id, string Status, string Total, DateTime CreatedAt, List<OrderSummaryItemDto> Items);

public record OrderSummaryItemDto(int ItemId, int ProductId, string Name, string? Image, int Quantity, string Price);
