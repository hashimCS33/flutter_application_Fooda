namespace Fooda.Api.Contracts;

public record LoginRequest(string Email, string Password);

public record ToggleFavoriteRequest(int ProductId);

public record CartItemRequest(int ProductId, int Quantity, decimal? Spicy, List<int>? Toppings, List<int>? SideOptions);

public record AddToCartRequest(List<CartItemRequest> Items);

public record CreateOrderRequest(List<CartItemRequest> Items);

public record UpdateUserRoleRequest(string Role);
