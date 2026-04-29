using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public record CreateRestaurantCommand(
 string Name,
 string Description,
 string Category,
 bool HasDelivary,
 string? ContactEmail,
 string? ContactNumber,
 string? City,
 string? Street,
 string? PostalCode
) : IRequest<int>;
