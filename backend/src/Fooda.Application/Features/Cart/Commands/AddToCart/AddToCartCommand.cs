using MediatR;

namespace Fooda.Application.Features.Cart.Commands.AddToCart;

public record AddToCartItem(int ProductId, int Quantity, decimal? Spicy, List<int>? Toppings, List<int>? SideOptions);

public record AddToCartCommand(List<AddToCartItem> Items) : IRequest;
