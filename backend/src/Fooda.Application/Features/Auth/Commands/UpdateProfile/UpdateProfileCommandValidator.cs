using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Validation;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Auth.Commands.UpdateProfile;

public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        RuleFor(x => x.Name).MaximumLength(255).When(x => x.Name is not null);

        RuleFor(x => x.Email)
            .EmailAddress()
            .MustAsync((email, cancellationToken) => BeUniqueEmail(context, currentUser.UserId, email!, cancellationToken))
            .WithMessage("The email has already been taken.")
            .When(x => x.Email is not null);

        RuleFor(x => x.Phone).MaximumLength(20).When(x => x.Phone is not null);
        RuleFor(x => x.Address).MaximumLength(255).When(x => x.Address is not null);
        RuleFor(x => x.Visa).MaximumLength(255).When(x => x.Visa is not null);
        RuleFor(x => x.Image).MustBeAllowedImage();
    }

    private static async Task<bool> BeUniqueEmail(IApplicationDbContext context, int? currentUserId, string email, CancellationToken cancellationToken)
    {
        return !await context.Users.AnyAsync(u => u.Email == email && u.Id != currentUserId, cancellationToken);
    }
}
