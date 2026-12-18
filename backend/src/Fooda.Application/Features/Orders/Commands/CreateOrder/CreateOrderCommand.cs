using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderItem(int ProductId, int Quantity, decimal? Spicy, List<int>? Toppings, List<int>? SideOptions);

public record CreateOrderCommand(List<CreateOrderItem> Items) : IRequest<OrderDetailDto>;
