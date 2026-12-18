using Fooda.Domain.Common;
using Fooda.Domain.Enums;

namespace Fooda.Domain.Entities;

public class Order : BaseEntity
{
    public int UserId { get; set; }

    public User? User { get; set; }

    public decimal Total { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public static Order Create(int userId)
    {
        return new Order
        {
            UserId = userId,
            Total = 0,
            Status = OrderStatus.Pending,
        };
    }

    public void AddItem(OrderItem item)
    {
        Items.Add(item);
    }

    /// <summary>Recomputes the order total from its items, mirroring the Laravel controller logic.</summary>
    public void RecalculateTotal()
    {
        Total = Math.Round(Items.Sum(i => i.LineTotal), 2);
    }
}
