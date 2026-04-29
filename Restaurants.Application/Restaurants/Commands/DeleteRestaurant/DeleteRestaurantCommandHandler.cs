using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Restaurants.Commands.DeleteRestaurant;

public class DeleteRestaurantCommandHandler(ILogger<DeleteRestaurantCommand> logger,IRestaurantsRepository restaurantsRepository) : IRequestHandler<DeleteRestaurantCommand,bool>
{
    private readonly ILogger<DeleteRestaurantCommand> _logger = logger;
    private readonly IRestaurantsRepository _restaurantsRepository = restaurantsRepository;

    public async Task<bool> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting restaurant by id : {id}.", request.Id);
        var restaurant = await _restaurantsRepository.GetByIdAsync(request.Id);
        if(restaurant is null)
            return false;
        await _restaurantsRepository.Delete(restaurant);
        return true;
    }
}
