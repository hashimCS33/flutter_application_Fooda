using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Categories.Queries.GetCategories;

public record GetCategoriesQuery : IRequest<List<CategoryDto>>;
