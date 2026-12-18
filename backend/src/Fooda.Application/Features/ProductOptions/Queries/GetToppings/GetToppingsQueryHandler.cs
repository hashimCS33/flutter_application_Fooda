using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Mappings;
using Fooda.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.ProductOptions.Queries.GetToppings;

public class GetToppingsQueryHandler : IRequestHandler<GetToppingsQuery, List<ToppingDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorage;

    public GetToppingsQueryHandler(IApplicationDbContext context, IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<List<ToppingDto>> Handle(GetToppingsQuery request, CancellationToken cancellationToken)
    {
        var toppings = await _context.Toppings.AsNoTracking().OrderBy(t => t.Name).ToListAsync(cancellationToken);

        return toppings.Select(t => t.ToDto(_fileStorage)).ToList();
    }
}
