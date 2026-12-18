using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.ProductOptions.Queries.GetSideOptions;

public record GetSideOptionsQuery : IRequest<List<SideOptionDto>>;
