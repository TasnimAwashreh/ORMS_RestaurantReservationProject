using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Context;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models.Entities;
using System.ComponentModel;

namespace RestaurantReservation.Db.Repositories
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly RestaurantReservationDbContext _context;

        public EmployeeRepo(RestaurantReservationDbContext context)
        {
            _context = context;
        }

        public async Task AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }

        public async Task<Employee?> GetEmployee(int id)
        {
            return await _context.Employees
                .Where(e => e.EmployeeId == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Employee>> GetEmployees()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task UpdateEmployee(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Employee>> ListEmployeesByPosition(string position)
        {
            return await _context.Employees.Where(s => s.Position == position).ToListAsync();
        }
    }
}
