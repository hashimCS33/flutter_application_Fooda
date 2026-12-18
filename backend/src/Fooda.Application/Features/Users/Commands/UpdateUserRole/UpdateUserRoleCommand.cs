using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Users.Commands.UpdateUserRole;

public record UpdateUserRoleCommand(int UserId, string Role) : IRequest<AdminUserDto>;
