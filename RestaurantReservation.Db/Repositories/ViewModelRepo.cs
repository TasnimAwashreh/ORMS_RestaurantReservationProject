using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Context;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantReservation.Db.Repositories
{
    public class ViewModelRepo : IViewModelRepo 
    {
        private readonly RestaurantReservationDbContext _context;

        public ViewModelRepo(RestaurantReservationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeRestaurantViewModel>> GetEmployeesWithRestaurants()
        {
            return await _context.EmployeeRestaurant.ToListAsync();
        }

        public async Task<List<ReservationCustomerRestaurantViewModel>> GetReservationsWithCustomersAndRestaurants()
        {
            return await _context.ReservationCustomerRestaurant.ToListAsync();
        }
    }
}
