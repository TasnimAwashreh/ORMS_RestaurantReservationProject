using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Context;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Repositories
{
    public class Revenue
    {
        public double Value { get; set; }
    }

    public class RestaurantRepo : IRestaurantRepo
    {
        private readonly RestaurantReservationDbContext _context;

        public RestaurantRepo(RestaurantReservationDbContext context)
        {
            _context = context;
        }

        public async Task AddRestaurant(Restaurant restaurant)
        {
            _context.Restaurants.Add(restaurant);
            await _context.SaveChangesAsync();
        }

        public async Task<Restaurant?> GetRestaurant(int id)
        {
            return await _context.Restaurants
                .Where(r => r.RestaurantId == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Restaurant>> GetRestaurants()
        {
            return await _context.Restaurants.ToListAsync();
        }

        public async Task UpdateRestaurant(Restaurant restaurant)
        {
            _context.Restaurants.Update(restaurant);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRestaurant(int id)
        {
            var restaurant = await _context.Restaurants.FindAsync(id);
            if (restaurant != null)
            {
                _context.Restaurants.Remove(restaurant);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<float> CalculateTotalRestaurantRevenue(int restaurantId)
        {
            var result = await _context.Set<Revenue>()
                .FromSqlInterpolated($"SELECT dbo.CalculateTotalRestaurantRevenue({restaurantId}) AS Value")
                .AsNoTracking()
                .FirstAsync();   

            return (float)result.Value;
        }
    }
}