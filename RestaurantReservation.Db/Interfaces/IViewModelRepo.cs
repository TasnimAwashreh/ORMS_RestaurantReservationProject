using RestaurantReservation.Db.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantReservation.Db.Interfaces
{
    public interface IViewModelRepo
    {
        Task<List<EmployeeRestaurantViewModel>> GetEmployeesWithRestaurants();
        Task<List<ReservationCustomerRestaurantViewModel>> GetReservationsWithCustomersAndRestaurants();
    }
}
