using Fooda.Domain.Entities;
using Fooda.Domain.Exceptions;
using Xunit;

namespace Fooda.Domain.Tests;

public class OrderTests
{
    [Fact]
    public void RecalculateTotal_SumsLineTotalsAndRounds()
    {
        var order = Order.Create(userId: 1);
        order.AddItem(OrderItem.Create(productId: 1, quantity: 2, spicy: null, unitPrice: 5.995m));
        order.AddItem(OrderItem.Create(productId: 2, quantity: 1, spicy: 0.2m, unitPrice: 2.995m));

        order.RecalculateTotal();

        Assert.Equal(Math.Round(2 * 5.995m + 2.995m, 2), order.Total);
    }

    [Fact]
    public void OrderItem_Create_WithQuantityLessThanOne_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => OrderItem.Create(productId: 1, quantity: 0, spicy: null, unitPrice: 1m));
    }

    [Fact]
    public void Product_Create_WithNegativePrice_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => Product.Create(categoryId: 1, name: "Bad", description: null, price: -1m, image: null));
    }
}
