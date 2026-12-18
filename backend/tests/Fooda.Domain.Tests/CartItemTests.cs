using Fooda.Domain.Entities;
using Fooda.Domain.Exceptions;
using Xunit;

namespace Fooda.Domain.Tests;

public class CartItemTests
{
    [Fact]
    public void Create_WithQuantityLessThanOne_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => CartItem.Create(userId: 1, productId: 1, quantity: 0, spicy: null));
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    public void Create_WithOutOfRangeSpicy_ThrowsDomainException(decimal spicy)
    {
        Assert.Throws<DomainException>(() => CartItem.Create(userId: 1, productId: 1, quantity: 1, spicy));
    }

    [Fact]
    public void CalculateSubtotal_SumsProductToppingsAndSideOptionsTimesQuantity()
    {
        var cartItem = CartItem.Create(userId: 1, productId: 1, quantity: 2, spicy: 0.5m);
        cartItem.Product = Product.Create(categoryId: 1, name: "Burger", description: null, price: 5m, image: null);
        cartItem.Toppings.Add(new Topping { Name = "Cheese", Price = 1m });
        cartItem.SideOptions.Add(new SideOption { Name = "Fries", Price = 1.5m });

        var subtotal = cartItem.CalculateSubtotal();

        Assert.Equal((5m + 1m + 1.5m) * 2, subtotal);
    }
}
