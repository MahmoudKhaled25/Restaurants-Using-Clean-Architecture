using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.Dtos;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Dishes.Queries.GetDishesForRestaurant;

public class GetDishesForRestaurantQueryHandler(ILogger<GetDishesForRestaurantQueryHandler> logger,IRestaurantsRepository restaurantsRepository,IDishesRepository dishesRepository) : IRequestHandler<GetDishesForRestaurantQuery, IEnumerable<DishDto>>
{
    private readonly ILogger<GetDishesForRestaurantQueryHandler> _logger = logger;
    private readonly IRestaurantsRepository _restaurantsRepository = restaurantsRepository;
    private readonly IDishesRepository _dishesRepository = dishesRepository;

    public async Task<IEnumerable<DishDto>> Handle(GetDishesForRestaurantQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retreving Dishes for restaurant with id {restaurantId}.", request.RestaurantId);
        var restaurant = await _restaurantsRepository.GetByIdAsync(request.RestaurantId);
        if (restaurant == null) 
            return Enumerable.Empty<DishDto>();
        var dishes = await _dishesRepository.GetAll(request.RestaurantId);

        var dishesDto = dishes.Adapt<IEnumerable<DishDto>>();

        return dishesDto;
    }
}