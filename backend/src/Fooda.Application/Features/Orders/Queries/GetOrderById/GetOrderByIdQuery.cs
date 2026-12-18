using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(int OrderId) : IRequest<OrderDetailDto>;
