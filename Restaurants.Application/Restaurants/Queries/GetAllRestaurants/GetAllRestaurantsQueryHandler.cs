using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants;

public class GetAllRestaurantsQueryHandler(ILogger<GetAllRestaurantsQueryHandler> logger,IRestaurantsRepository restaurantsRepository) : IRequestHandler<GetAllRestaurantsQuery, IEnumerable<RestaurantDto>>
{
    private readonly ILogger<GetAllRestaurantsQueryHandler> _logger = logger;
    private readonly IRestaurantsRepository _restaurantsRepository = restaurantsRepository;

    public async Task<IEnumerable<RestaurantDto>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting all restaurants.");
        var restaurants = await _restaurantsRepository.GetAllAsync();

        var restaurantsDtos = restaurants.Adapt<IEnumerable<RestaurantDto>>();
        return restaurantsDtos!;
    }
}
