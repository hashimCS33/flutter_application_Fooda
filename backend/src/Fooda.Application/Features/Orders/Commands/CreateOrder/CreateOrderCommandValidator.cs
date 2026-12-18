using Fooda.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Fooda.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator(IApplicationDbContext context)
    {
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).NotNull();

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .MustAsync((productId, cancellationToken) => context.Products.AnyAsync(p => p.Id == productId, cancellationToken))
                .WithMessage("The selected product id is invalid.");

            item.RuleFor(i => i.Quantity).GreaterThanOrEqualTo(1);

            item.RuleFor(i => i.Spicy).InclusiveBetween(0m, 1m).When(i => i.Spicy.HasValue);

            item.RuleForEach(i => i.Toppings)
                .MustAsync((toppingId, cancellationToken) => context.Toppings.AnyAsync(t => t.Id == toppingId, cancellationToken))
                .WithMessage("The selected topping id is invalid.");

            item.RuleForEach(i => i.SideOptions)
                .MustAsync((sideOptionId, cancellationToken) => context.SideOptions.AnyAsync(s => s.Id == sideOptionId, cancellationToken))
                .WithMessage("The selected side option id is invalid.");
        });
    }
}
