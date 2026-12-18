using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Auth.Commands.UpdateProfile;

public record UpdateProfileCommand(
    string? Name,
    string? Email,
    string? Phone,
    string? Address,
    string? Visa,
    IUploadedFile? Image,
    bool RemoveImage) : IRequest<UserDto>;
