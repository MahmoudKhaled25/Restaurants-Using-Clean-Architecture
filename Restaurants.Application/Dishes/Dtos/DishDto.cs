using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Dishes.Dtos;

public class DishDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public int? KiloCalories { get; set; }

    public static DishDto FromEntity(Dish dish)
    {
        return new DishDto() {
            Description = dish.Description,
            Price = dish.Price,
            Id = dish.Id,
            KiloCalories=dish.KiloCalories,
            Name = dish.Name,
        };

    }
}