using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Context;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Repositories
{
    public class MenuItemRepo : IMenuItemRepo
    {
        private readonly RestaurantReservationDbContext _context;

        public MenuItemRepo(RestaurantReservationDbContext context)
        {
            _context = context;
        }

        public async Task AddMenuItem(MenuItem item)
        {
            _context.MenuItems.Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task<MenuItem?> GetMenuItem(int id)
        {
            return await _context.MenuItems
                .Where(m => m.ItemId == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<MenuItem>> GetMenuItems()
        {
            return await _context.MenuItems.ToListAsync();
        }

        public async Task UpdateMenuItem(MenuItem item)
        {
            _context.MenuItems.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteMenuItem(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item != null)
            {
                _context.MenuItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<MenuItem>> ListMenuItemsByReservationId(int reservationId)
        {
            return await _context.OrderItems
                .Where(oi => oi.Order.ReservationId == reservationId)
                .Select(oi => oi.MenuItem)
                .ToListAsync();
        }
    }
}
