using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Context;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Repositories
{
    public class ReservationRepo : IReservationRepo
    {
        private readonly RestaurantReservationDbContext _context;

        public ReservationRepo(RestaurantReservationDbContext context)
        {
            _context = context;
        }

        public async Task AddReservation(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
        }

        public async Task<Reservation?> GetReservation(int id)
        {
            return await _context.Reservations
                .Where(r => r.ReservationId == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Reservation>> GetReservations()
        {
            return await _context.Reservations.ToListAsync();
        }

        public async Task UpdateReservation(Reservation reservation)
        {
            _context.Reservations.Update(reservation);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteReservation(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Reservation>> GetReservationsByCustomer(int customerId)
        {
            return await _context.Reservations.Where(s => s.CustomerId == customerId).ToListAsync();
        }
    }
    
}
