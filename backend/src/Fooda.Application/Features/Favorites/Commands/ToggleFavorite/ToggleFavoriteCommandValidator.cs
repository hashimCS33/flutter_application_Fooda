using Fooda.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Favorites.Commands.ToggleFavorite;

public class ToggleFavoriteCommandValidator : AbstractValidator<ToggleFavoriteCommand>
{
    public ToggleFavoriteCommandValidator(IApplicationDbContext context)
    {
        RuleFor(x => x.ProductId)
            .MustAsync((productId, cancellationToken) => context.Products.AnyAsync(p => p.Id == productId, cancellationToken))
            .WithMessage("The selected product id is invalid.");
    }
}
