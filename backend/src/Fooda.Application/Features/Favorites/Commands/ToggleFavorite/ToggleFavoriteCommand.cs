using MediatR;

namespace Fooda.Application.Features.Favorites.Commands.ToggleFavorite;

public record ToggleFavoriteCommand(int ProductId) : IRequest<ToggleFavoriteResult>;

public record ToggleFavoriteResult(bool Favorited);
