using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string Name,
    string Email,
    string? Phone,
    string Password,
    IUploadedFile? Image) : IRequest<AuthResult>;
