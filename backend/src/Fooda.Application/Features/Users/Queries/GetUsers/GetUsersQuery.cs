using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Users.Queries.GetUsers;

public record GetUsersQuery : IRequest<IReadOnlyList<AdminUserDto>>;
