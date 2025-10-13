using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Context;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Repositories
{
    public class CustomerRepo : ICustomerRepo
    {
        private readonly RestaurantReservationDbContext _context;

        public CustomerRepo(RestaurantReservationDbContext context)
        {
            _context = context;
        }

        public async Task AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<Customer?> GetCustomer(int id)
        {
            return await _context.Customers
                .Where(c => c.CustomerId == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Customer>> GetCustomers()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task UpdateCustomer(Customer customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Customer>> FindCustomersByPartySize(int minPartySize)
        {
            var customers = await _context.Customers
                .FromSqlInterpolated($@"EXEC dbo.GetCustomersByPartySize {minPartySize}")
                .AsNoTracking()
                .ToListAsync();

            return customers;
        }
    }
}
