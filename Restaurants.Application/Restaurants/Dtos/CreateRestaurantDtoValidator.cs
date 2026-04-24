using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Restaurants.Dtos;

public class CreateRestaurantDtoValidator : AbstractValidator<CreateRestaurantDto>
{
    public CreateRestaurantDtoValidator()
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
