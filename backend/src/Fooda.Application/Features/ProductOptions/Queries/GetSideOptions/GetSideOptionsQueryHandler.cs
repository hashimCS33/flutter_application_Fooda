using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Mappings;
using Fooda.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.ProductOptions.Queries.GetSideOptions;

public class GetSideOptionsQueryHandler : IRequestHandler<GetSideOptionsQuery, List<SideOptionDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorage;

    public GetSideOptionsQueryHandler(IApplicationDbContext context, IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<List<SideOptionDto>> Handle(GetSideOptionsQuery request, CancellationToken cancellationToken)
    {
        var sideOptions = await _context.SideOptions.AsNoTracking().OrderBy(s => s.Name).ToListAsync(cancellationToken);

        return sideOptions.Select(s => s.ToDto(_fileStorage)).ToList();
    }
}
