using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Mappings;
using Fooda.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Favorites.Queries.GetFavorites;

public class GetFavoritesQueryHandler : IRequestHandler<GetFavoritesQuery, List<ProductDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IFileStorageService _fileStorage;

    public GetFavoritesQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser, IFileStorageService fileStorage)
    {
        _context = context;
        _currentUser = currentUser;
        _fileStorage = fileStorage;
    }

    public async Task<List<ProductDto>> Handle(GetFavoritesQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;

        var products = await _context.Favorites
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.Id)
            .Include(f => f.Product!.Category)
            .Select(f => f.Product!)
            .ToListAsync(cancellationToken);

        return products.Select(p => p.ToDto(_fileStorage)).ToList();
    }
}
