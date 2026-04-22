using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Infrastructure.Seeders;

public interface IRestaurantSeeder
{
    Task Seed();
}
