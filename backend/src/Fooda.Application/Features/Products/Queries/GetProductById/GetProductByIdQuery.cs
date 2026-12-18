using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(int ProductId) : IRequest<ProductDto>;
