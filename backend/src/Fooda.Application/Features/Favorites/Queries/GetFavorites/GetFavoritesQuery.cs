using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Favorites.Queries.GetFavorites;

public record GetFavoritesQuery : IRequest<List<ProductDto>>;
