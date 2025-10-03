using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Interfaces
{
    public interface IOrderRepo
    {
        Task AddOrder(Order order);
        Task<Order?> GetOrder(int id);
        Task<List<Order>> GetOrders();
        Task UpdateOrder(Order order);
        Task DeleteOrder(int id);
        Task<List<Order>> GetOrdersByReservationIdIncludeMenuItems(int reservationId);
        Task<float> CalculateAverageOrderAmount(int employeeId);
    }
}
