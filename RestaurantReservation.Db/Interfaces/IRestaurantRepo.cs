using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Interfaces
{
    public interface IRestaurantRepo
    {
        Task AddRestaurant(Restaurant restaurant);
        Task<Restaurant?> GetRestaurant(int id);
        Task<List<Restaurant>> GetRestaurants();
        Task UpdateRestaurant(Restaurant restaurant);
        Task DeleteRestaurant(int id);
        Task<float> CalculateTotalRestaurantRevenue(int restaurantId);
    }
}
