using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Restaurants.Application.Restaurants;
using Restaurants.Application.Restaurants.Dtos;

namespace Restaurants_Using_Clean_Architecture.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RestaurantsController(IRestaurantsService restaurantsService) : ControllerBase
{
    private readonly IRestaurantsService _restaurantsService = restaurantsService;

    [HttpGet("")]
    public async Task<IActionResult> GetAll()
    {
        var restaurants = await _restaurantsService.GetAllRestaurants();
        return Ok(restaurants);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> Get([FromRoute] int id)
    {
        var restaurant = await _restaurantsService.GetById(id);
        return restaurant == null ? NotFound() : Ok(restaurant);
    }
    [HttpPost("")]
    public async Task<IActionResult> CreateRestaurant([FromBody] CreateRestaurantDto request)
    {
        var id = await _restaurantsService.Create(request);
        return CreatedAtAction(nameof(Get), new { id }, null); 
    }
}
