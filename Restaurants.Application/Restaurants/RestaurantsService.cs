using Mapster;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Restaurants;

internal class RestaurantsService(IRestaurantsRepository restaurantsRepository, ILogger<RestaurantsService> logger) : IRestaurantsService
{
    private readonly IRestaurantsRepository _restaurantsRepository = restaurantsRepository;
    private readonly ILogger<RestaurantsService> _logger = logger;

    public async Task<IEnumerable<RestaurantDto>> GetAllRestaurants()
    {
        _logger.LogInformation("Getting all restaurants.");
        var restaurants = await _restaurantsRepository.GetAllAsync();

        var restaurantsDtos = restaurants.Adapt<IEnumerable<RestaurantDto>>();
        return restaurantsDtos!;
    }

    public async Task<RestaurantDto?> GetById(int id)
    {
        _logger.LogInformation("Getting restaurant by id : {id}.",id);
        var restaurant = await _restaurantsRepository.GetByIdAsync(id);

        var restaurantDto = restaurant.Adapt<RestaurantDto>();

        return restaurantDto == null ? null : restaurantDto;
      
    }
    public async Task<int> Create(CreateRestaurantDto request)
    {
        _logger.LogInformation("Creating a new restaurant.");
        var restaurant = request.Adapt<Restaurant>();
        int id = await _restaurantsRepository.Create(restaurant);
        return id;

    }
}
