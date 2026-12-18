using Fooda.Application.Common.Exceptions;
using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Mappings;
using Fooda.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Products.Queries.GetProductById;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorage;

    public GetProductByIdQueryHandler(IApplicationDbContext context, IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Product), request.ProductId);

        return product.ToDto(_fileStorage);
    }
}
