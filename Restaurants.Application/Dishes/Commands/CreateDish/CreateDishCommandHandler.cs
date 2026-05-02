using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandHandler(ILogger<CreateDishCommandHandler> logger,IRestaurantsRepository restaurantsRepository,IDishesRepository dishesRepository) : IRequestHandler<CreateDishCommand, int?>
{
    private readonly ILogger<CreateDishCommandHandler> _logger = logger;
    private readonly IRestaurantsRepository _restaurantsRepository = restaurantsRepository;
    private readonly IDishesRepository _dishesRepository = dishesRepository;

    public async Task<int?> Handle(CreateDishCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating new dish {@DishRequest}", request);
        var restaurant = await _restaurantsRepository.GetByIdAsync(request.RestaurantId);
        if(restaurant == null) 
            return null;

        var dish = request.Adapt<Dish>();

        var dishId = await _dishesRepository.Create(dish);
        return dishId;

    }
}
