using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.ProductOptions.Queries.GetToppings;

public record GetToppingsQuery : IRequest<List<ToppingDto>>;
