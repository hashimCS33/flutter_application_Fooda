namespace Fooda.Application.Common.Models;

/// <summary>Full order representation, used by `CreateOrder` and `GetOrderById` (mirrors the
/// raw Eloquent model serialization the Laravel `OrderController::store`/`show` returned).</summary>
public record OrderDetailDto(
    int Id,
    int UserId,
    string Total,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<OrderItemDetailDto> Items);

public record OrderItemDetailDto(
    int Id,
    int OrderId,
    int ProductId,
    int Quantity,
    decimal? Spicy,
    string Price,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    ProductDto? Product,
    List<ToppingDto> Toppings,
    List<SideOptionDto> SideOptions);
