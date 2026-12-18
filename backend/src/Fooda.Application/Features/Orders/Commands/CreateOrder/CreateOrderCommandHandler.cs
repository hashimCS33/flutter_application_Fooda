using Fooda.Application.Common.Exceptions;
using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Mappings;
using Fooda.Application.Common.Models;
using Fooda.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IFileStorageService _fileStorage;

    public CreateOrderCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser, IFileStorageService fileStorage)
    {
        _context = context;
        _currentUser = currentUser;
        _fileStorage = fileStorage;
    }

    public async Task<OrderDetailDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;

        var order = Order.Create(userId);

        foreach (var item in request.Items)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == item.ProductId, cancellationToken)
                ?? throw new NotFoundException(nameof(Product), item.ProductId);

            var toppings = item.Toppings is { Count: > 0 }
                ? await _context.Toppings.Where(t => item.Toppings.Contains(t.Id)).ToListAsync(cancellationToken)
                : new List<Topping>();

            var sideOptions = item.SideOptions is { Count: > 0 }
                ? await _context.SideOptions.Where(s => item.SideOptions.Contains(s.Id)).ToListAsync(cancellationToken)
                : new List<SideOption>();

            var unitPrice = product.Price + toppings.Sum(t => t.Price) + sideOptions.Sum(s => s.Price);

            var orderItem = OrderItem.Create(product.Id, item.Quantity, item.Spicy, unitPrice);
            orderItem.Product = product;

            foreach (var topping in toppings)
            {
                orderItem.Toppings.Add(topping);
            }

            foreach (var sideOption in sideOptions)
            {
                orderItem.SideOptions.Add(sideOption);
            }

            order.AddItem(orderItem);
        }

        order.RecalculateTotal();
        _context.Orders.Add(order);

        // Checking out clears whatever the user had in their cart.
        var cartItems = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync(cancellationToken);
        foreach (var cartItem in cartItems)
        {
            _context.CartItems.Remove(cartItem);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return order.ToDetailDto(_fileStorage);
    }
}
