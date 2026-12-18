using Fooda.Application.Common.Exceptions;
using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Mappings;
using Fooda.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Auth.Commands.UpdateProfile;

public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, UserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IFileStorageService _fileStorage;

    public UpdateProfileCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser, IFileStorageService fileStorage)
    {
        _context = context;
        _currentUser = currentUser;
        _fileStorage = fileStorage;
    }

    public async Task<UserDto> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), userId);

        if (request.Image is not null)
        {
            _fileStorage.Delete(user.Image);
            user.Image = await _fileStorage.SaveAsync(request.Image, "users", cancellationToken);
        }
        else if (request.RemoveImage)
        {
            _fileStorage.Delete(user.Image);
            user.Image = null;
        }

        user.UpdateProfile(request.Name, request.Email, request.Phone, request.Address, request.Visa);

        await _context.SaveChangesAsync(cancellationToken);

        return user.ToDto(_fileStorage);
    }
}
