using Mapster;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.Restaurants.Mapping;

public class MappingConfigurations : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Restaurant, RestaurantDto>()
            .Map(dest => dest.City, src => src.Address == null ? null : src.Address.City)
            .Map(dest => dest.Street, src => src.Address == null ? null : src.Address.Street)
            .Map(dest => dest.PostalCode, src => src.Address == null ? null : src.Address.PostalCode);

        config.NewConfig<CreateRestaurantCommand, Restaurant>()
             .Map(dest => dest.Address, src =>
                 src.City == null && src.Street == null && src.PostalCode == null
                     ? null
                     : new Address
                     {
                         City = src.City,
                         Street = src.Street,
                         PostalCode = src.PostalCode
                     });
    }
}
