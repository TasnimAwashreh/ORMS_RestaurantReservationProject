using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Interfaces
{
    public interface ICustomerRepo
    {
        Task AddCustomer(Customer customer);
        Task<Customer?> GetCustomer(int id);
        Task<List<Customer>> GetCustomers();
        Task UpdateCustomer(Customer customer);
        Task DeleteCustomer(int id);
        Task<List<Customer>> FindCustomersByPartySize(int partySize);
    }
}
