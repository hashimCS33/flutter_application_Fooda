using Fooda.Application.Common.Models;
using MediatR;

namespace Fooda.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResult>;
