using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Orders.Queries.GetOrders;

public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, List<OrderSummaryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IFileStorageService _fileStorage;

    public GetOrdersQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser, IFileStorageService fileStorage)
    {
        _context = context;
        _currentUser = currentUser;
        _fileStorage = fileStorage;
    }

    public async Task<List<OrderSummaryDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;

        var orders = await _context.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.Id)
            .ToListAsync(cancellationToken);

        return orders.Select(order => new OrderSummaryDto(
            Id: order.Id,
            Status: order.Status.ToString().ToLowerInvariant(),
            Total: DecimalFormat.Money(order.Total),
            CreatedAt: order.CreatedAtUtc,
            Items: order.Items.Select(item => new OrderSummaryItemDto(
                ItemId: item.Id,
                ProductId: item.ProductId,
                Name: item.Product?.Name ?? string.Empty,
                Image: _fileStorage.BuildPublicUrl(item.Product?.Image),
                Quantity: item.Quantity,
                Price: DecimalFormat.Money(item.Price))).ToList()))
            .ToList();
    }
}
