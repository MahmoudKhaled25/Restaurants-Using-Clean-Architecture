using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Infrastructure.Repositories;

internal class DishesRepository(ApplicationDbContext context) : IDishesRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<int> Create(Dish dish)
    {
        _context.Dishes.Add(dish);
        await _context.SaveChangesAsync();
        return dish.Id; 
        
    }

    public async Task<IEnumerable<Dish>> GetAll(int restaurantId) => 
        await _context.Dishes.Where(x => x.RestaurantId ==  restaurantId).ToListAsync();




}
