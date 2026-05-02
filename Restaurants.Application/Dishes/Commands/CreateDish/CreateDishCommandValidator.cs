using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandValidator : AbstractValidator<CreateDishCommand>
{
    public CreateDishCommandValidator()
    {
        RuleFor(x => x.Name)
            .Length(3, 100)
            .NotEmpty()
            ;
        RuleFor(x => x.Description)
            .NotEmpty();

        RuleFor(x => x.Price)
                .NotEmpty()
                .GreaterThanOrEqualTo(0);

        RuleFor(x => x.KiloCalories)
            .GreaterThanOrEqualTo(0 ); 

    }
}
