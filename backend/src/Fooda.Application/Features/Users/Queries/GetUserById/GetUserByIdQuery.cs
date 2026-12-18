using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Users.Queries.GetUserById;

public record GetUserByIdQuery(int UserId) : IRequest<AdminUserDto>;
