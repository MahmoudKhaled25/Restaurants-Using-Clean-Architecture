using MediatR;
using Restaurants.Application.Dishes.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Dishes.Queries.GetDishesForRestaurant;

public record GetDishesForRestaurantQuery(int RestaurantId) : IRequest<IEnumerable<DishDto>>;

