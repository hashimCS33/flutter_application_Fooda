using FluentValidation;
using Fooda.Domain.Entities;

namespace Fooda.Application.Features.Users.Commands.UpdateUserRole;

public class UpdateUserRoleCommandValidator : AbstractValidator<UpdateUserRoleCommand>
{
    public UpdateUserRoleCommandValidator()
    {
        RuleFor(x => x.Role)
            .Must(role => UserRoles.All.Contains(role))
            .WithMessage($"The role must be one of: {string.Join(", ", UserRoles.All)}.");
    }
}
