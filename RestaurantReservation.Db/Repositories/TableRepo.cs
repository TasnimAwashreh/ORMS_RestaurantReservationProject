using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Context;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Repositories
{
    public class TableRepo : ITableRepo
    {
        private readonly RestaurantReservationDbContext _context;

        public TableRepo(RestaurantReservationDbContext context)
        {
            _context = context;
        }

        public async Task AddTable(Table table)
        {
            _context.Tables.Add(table);
            await _context.SaveChangesAsync();
        }

        public async Task<Table?> GetTable(int id)
        {
            return await _context.Tables
                .Where(t => t.TableId == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Table>> GetTables()
        {
            return await _context.Tables.ToListAsync();
        }

        public async Task UpdateTable(Table table)
        {
            _context.Tables.Update(table);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTable(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table != null)
            {
                _context.Tables.Remove(table);
                await _context.SaveChangesAsync();
            }
        }
    }
}
