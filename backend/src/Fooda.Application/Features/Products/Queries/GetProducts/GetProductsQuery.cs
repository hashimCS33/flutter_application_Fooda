using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Products.Queries.GetProducts;

public record GetProductsQuery(string? Name, int? CategoryId) : IRequest<List<ProductDto>>;
