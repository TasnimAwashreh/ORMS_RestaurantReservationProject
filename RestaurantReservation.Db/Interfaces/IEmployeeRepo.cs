using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Interfaces
{
    public interface IEmployeeRepo
    {
        Task AddEmployee(Employee employee);
        Task<Employee?> GetEmployee(int id);
        Task<List<Employee>> GetEmployees();
        Task UpdateEmployee(Employee employee);
        Task DeleteEmployee(int id);
        Task<List<Employee>> ListEmployeesByPosition(string position);
    }
}
