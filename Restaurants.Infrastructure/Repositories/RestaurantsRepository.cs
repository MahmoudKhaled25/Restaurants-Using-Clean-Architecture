using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.Infrastructure.Repositories;

internal class RestaurantsRepository(ApplicationDbContext context) : IRestaurantsRepository
{
    private readonly ApplicationDbContext _context = context;

 

    public async Task<IEnumerable<Restaurant>> GetAllAsync()
    {
        var restaurants = await _context.Restaurants
                        .Include(r => r.Dishes)
                        .AsNoTracking()
                        .ToListAsync();
        return restaurants;
    }

    public async Task<Restaurant?> GetByIdAsync(int id)
    {
        var result = await _context.Restaurants.Include(x => x.Dishes).FirstOrDefaultAsync(x => x.Id == id);
        return result is null ? null : result;
    }
    public async Task<int> Create(Restaurant restaurant)
    {
        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();
        return restaurant.Id;
    }

    public async Task Delete(Restaurant restaurant)
    {
         _context.Remove(restaurant);
        await _context.SaveChangesAsync();
    }
}
