using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Interfaces
{
    public interface IMenuItemRepo
    {
        Task AddMenuItem(MenuItem menuItem);
        Task<MenuItem?> GetMenuItem(int id);
        Task<List<MenuItem>> GetMenuItems();
        Task UpdateMenuItem(MenuItem menuItem);
        Task DeleteMenuItem(int id);
        Task<List<MenuItem>> ListMenuItemsByReservationId(int reservationId);
    }
}
