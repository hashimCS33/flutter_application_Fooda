using MediatR;

namespace Fooda.Application.Features.Cart.Queries.GetCart;

public record GetCartQuery : IRequest<CartResponse>;

/// <summary>
/// Intentionally mirrors the bespoke shape the Laravel `CartController::index` built by hand
/// (not the generic `{status, message, data}` envelope): nested option objects expose an
/// "image" key holding the fully-qualified URL, matching `CartitemModel`/`Topping`/`Options`
/// in the Flutter app's `cart_model.dart`.
/// </summary>
public record CartResponse(int Id, string TotalPrice, List<CartLineItem> Items);

public record CartLineItem(
    int ItemId,
    int ProductId,
    string Name,
    string? Image,
    int Quantity,
    string Price,
    decimal? Spicy,
    List<CartOption> Toppings,
    List<CartOption> SideOptions);

public record CartOption(int Id, string Name, string Price, string? Image);
