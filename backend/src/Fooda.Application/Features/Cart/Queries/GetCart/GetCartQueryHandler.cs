using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Cart.Queries.GetCart;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IFileStorageService _fileStorage;

    public GetCartQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser, IFileStorageService fileStorage)
    {
        _context = context;
        _currentUser = currentUser;
        _fileStorage = fileStorage;
    }

    public async Task<CartResponse> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;

        var cartItems = await _context.CartItems
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .Include(c => c.Product)
            .Include(c => c.Toppings)
            .Include(c => c.SideOptions)
            .OrderByDescending(c => c.Id)
            .ToListAsync(cancellationToken);

        var total = cartItems.Sum(c => c.CalculateSubtotal());

        var items = cartItems.Select(c => new CartLineItem(
            ItemId: c.Id,
            ProductId: c.ProductId,
            Name: c.Product!.Name,
            Image: _fileStorage.BuildPublicUrl(c.Product.Image),
            Quantity: c.Quantity,
            Price: DecimalFormat.Money(c.Product.Price),
            Spicy: c.Spicy,
            Toppings: c.Toppings.Select(t => new CartOption(t.Id, t.Name, DecimalFormat.Money(t.Price), _fileStorage.BuildPublicUrl(t.Image))).ToList(),
            SideOptions: c.SideOptions.Select(s => new CartOption(s.Id, s.Name, DecimalFormat.Money(s.Price), _fileStorage.BuildPublicUrl(s.Image))).ToList()))
            .ToList();

        return new CartResponse(userId, DecimalFormat.Money(total), items);
    }
}
