using Fooda.Application.Common.Interfaces;
using Fooda.Application.Common.Validation;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Auth.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator(IApplicationDbContext context)
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MustAsync((email, cancellationToken) => BeUniqueEmail(context, email, cancellationToken))
            .WithMessage("The email has already been taken.");

        RuleFor(x => x.Phone).MaximumLength(20);

        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);

        RuleFor(x => x.Image).MustBeAllowedImage();
    }

    private static async Task<bool> BeUniqueEmail(IApplicationDbContext context, string email, CancellationToken cancellationToken)
    {
        return !await context.Users.AnyAsync(u => u.Email == email, cancellationToken);
    }
}
