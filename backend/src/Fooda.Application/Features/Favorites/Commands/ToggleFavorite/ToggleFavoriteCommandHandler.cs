using Fooda.Application.Common.Interfaces;
using Fooda.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Favorites.Commands.ToggleFavorite;

public class ToggleFavoriteCommandHandler : IRequestHandler<ToggleFavoriteCommand, ToggleFavoriteResult>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ToggleFavoriteCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ToggleFavoriteResult> Handle(ToggleFavoriteCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;

        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == request.ProductId, cancellationToken);

        if (favorite is not null)
        {
            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync(cancellationToken);

            return new ToggleFavoriteResult(false);
        }

        _context.Favorites.Add(new Favorite { UserId = userId, ProductId = request.ProductId });
        await _context.SaveChangesAsync(cancellationToken);

        return new ToggleFavoriteResult(true);
    }
}
