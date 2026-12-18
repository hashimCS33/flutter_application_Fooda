using Fooda.Application.Common.Interfaces;
using Fooda.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Cart.Commands.AddToCart;

public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public AddToCartCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;

        foreach (var item in request.Items)
        {
            var cartItem = CartItem.Create(userId, item.ProductId, item.Quantity, item.Spicy);

            if (item.Toppings is { Count: > 0 })
            {
                var toppings = await _context.Toppings.Where(t => item.Toppings.Contains(t.Id)).ToListAsync(cancellationToken);
                foreach (var topping in toppings)
                {
                    cartItem.Toppings.Add(topping);
                }
            }

            if (item.SideOptions is { Count: > 0 })
            {
                var sideOptions = await _context.SideOptions.Where(s => item.SideOptions.Contains(s.Id)).ToListAsync(cancellationToken);
                foreach (var sideOption in sideOptions)
                {
                    cartItem.SideOptions.Add(sideOption);
                }
            }

            _context.CartItems.Add(cartItem);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
