using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Restaurants.Queries.GetRestaurantById;

public class GetRestaurantByIdQueryHandler(ILogger<GetRestaurantByIdQueryHandler> logger,IRestaurantsRepository restaurantsRepository) : IRequestHandler<GetRestaurantByIdQuery, RestaurantDto?>
{
    private readonly ILogger<GetRestaurantByIdQueryHandler> _logger = logger;
    private readonly IRestaurantsRepository _restaurantsRepository = restaurantsRepository;

    public async Task<RestaurantDto?> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting restaurant by id : {id}.", request.Id);
        var restaurant = await _restaurantsRepository.GetByIdAsync(request.Id);

        var restaurantDto = restaurant.Adapt<RestaurantDto>();

        return restaurantDto == null ? null : restaurantDto;
    }
}
