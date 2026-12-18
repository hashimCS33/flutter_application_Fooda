using Fooda.Application.Common.Exceptions;
using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Mappings;
using Fooda.Application.Common.Models;
using Fooda.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Users.Commands.UpdateUserRole;

public class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, AdminUserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorage;

    public UpdateUserRoleCommandHandler(IApplicationDbContext context, IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<AdminUserDto> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        if (user.Role == UserRoles.Admin
            && request.Role != UserRoles.Admin
            && !await _context.Users.AnyAsync(u => u.Id != user.Id && u.Role == UserRoles.Admin, cancellationToken))
        {
            throw new ConflictException("The last admin cannot be demoted.");
        }

        user.Role = request.Role;
        await _context.SaveChangesAsync(cancellationToken);

        return user.ToAdminDto(_fileStorage);
    }
}
