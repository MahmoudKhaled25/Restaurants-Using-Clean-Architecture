using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Dishes.Commands.CreateDish;
using Restaurants.Application.Dishes.Queries.GetDishesForRestaurant;

namespace Restaurants_Using_Clean_Architecture.Controllers;

[Route("api/restaurant/{restaurantId}/[controller]")]
[ApiController]
public class DishesController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpPost("")]
    public async Task<IActionResult> CreateDish([FromRoute] int restaurantId,[FromBody]CreateDishCommand command)
    {
        var newCommand = command with { RestaurantId = restaurantId };

        await _mediator.Send(newCommand);
        return Created();
        
    }
    [HttpGet("")]
    public async Task<IActionResult> GetAll([FromRoute] int restaurantId)
    {
      var result =  await _mediator.Send(new GetDishesForRestaurantQuery(restaurantId));
        return Ok(result);
    }
}
