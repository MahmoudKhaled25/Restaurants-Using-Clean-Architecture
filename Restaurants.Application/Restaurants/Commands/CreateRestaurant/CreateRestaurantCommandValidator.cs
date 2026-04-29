using FluentValidation;
using Restaurants.Application.Restaurants.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandValidator : AbstractValidator<CreateRestaurantCommand>
{
    public CreateRestaurantCommandValidator()
    {
        RuleFor(x => x.Name)
            .Length(3,100)
            .NotEmpty()
            ;
        RuleFor(x => x.Description)
            .NotEmpty();

        RuleFor(x => x.Category)
                .NotEmpty();

        RuleFor(x => x.ContactEmail)
            .EmailAddress()
            .NotEmpty();

        RuleFor(x => x.ContactNumber)
            .NotEmpty();
    }
}
