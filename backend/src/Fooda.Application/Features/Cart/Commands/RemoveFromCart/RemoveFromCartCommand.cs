using MediatR;

namespace Fooda.Application.Features.Cart.Commands.RemoveFromCart;

public record RemoveFromCartCommand(int CartItemId) : IRequest;
