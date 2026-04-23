using Microsoft.Extensions.Logging;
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

    public async Task<IEnumerable<Restaurant>> GetAllRestaurants()
    {
        _logger.LogInformation("Getting all restaurants.");
        var restaurants = await _restaurantsRepository.GetAllAsync();
        return restaurants;
    }

    public async Task<Restaurant?> GetById(int id)
    {
        _logger.LogInformation("Getting restaurant by id : {id}.",id);
        var restaurant = await _restaurantsRepository.GetByIdAsync(id);
        return restaurant == null ? null : restaurant;
       

    }
}
