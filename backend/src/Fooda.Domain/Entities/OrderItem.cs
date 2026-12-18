using Fooda.Domain.Common;
using Fooda.Domain.Exceptions;

namespace Fooda.Domain.Entities;

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }

    public Order? Order { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public int Quantity { get; set; } = 1;

    public decimal? Spicy { get; set; }

    /// <summary>Unit price snapshot (product + toppings + side options) at order time.</summary>
    public decimal Price { get; set; }

    public ICollection<Topping> Toppings { get; set; } = new List<Topping>();

    public ICollection<SideOption> SideOptions { get; set; } = new List<SideOption>();

    public static OrderItem Create(int productId, int quantity, decimal? spicy, decimal unitPrice)
    {
        if (quantity < 1)
        {
            throw new DomainException("Order item quantity must be at least 1.");
        }

        return new OrderItem
        {
            ProductId = productId,
            Quantity = quantity,
            Spicy = spicy,
            Price = unitPrice,
        };
    }

    public decimal LineTotal => Price * Quantity;
}
