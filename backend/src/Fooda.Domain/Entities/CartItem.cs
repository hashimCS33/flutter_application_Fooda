using Fooda.Domain.Common;
using Fooda.Domain.Exceptions;

namespace Fooda.Domain.Entities;

public class CartItem : BaseEntity
{
    public int UserId { get; set; }

    public User? User { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public int Quantity { get; set; } = 1;

    public decimal? Spicy { get; set; }

    public ICollection<Topping> Toppings { get; set; } = new List<Topping>();

    public ICollection<SideOption> SideOptions { get; set; } = new List<SideOption>();

    public static CartItem Create(int userId, int productId, int quantity, decimal? spicy)
    {
        if (quantity < 1)
        {
            throw new DomainException("Cart item quantity must be at least 1.");
        }

        if (spicy is < 0 or > 1)
        {
            throw new DomainException("Spicy level must be between 0 and 1.");
        }

        return new CartItem
        {
            UserId = userId,
            ProductId = productId,
            Quantity = quantity,
            Spicy = spicy,
        };
    }

    /// <summary>
    /// Mirrors the `subtotal` accessor from the Laravel CartItem model. Requires
    /// Product, Toppings and SideOptions to be loaded.
    /// </summary>
    public decimal CalculateSubtotal()
    {
        var productPrice = Product?.Price ?? 0m;
        var toppingsTotal = Toppings.Sum(t => t.Price);
        var sideOptionsTotal = SideOptions.Sum(s => s.Price);

        return (productPrice + toppingsTotal + sideOptionsTotal) * Quantity;
    }
}
