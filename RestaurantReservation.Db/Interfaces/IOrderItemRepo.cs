using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Interfaces
{
    public interface IOrderItemRepo
    {
        Task AddOrderItem(OrderItem orderItem);
        Task<OrderItem?> GetOrderItem(int id);
        Task<List<OrderItem>> GetOrderItems();
        Task UpdateOrderItem(OrderItem orderItem);
        Task DeleteOrderItem(int id);
    }
}
