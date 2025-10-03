using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Interfaces
{
    public interface IReservationRepo
    {
        Task AddReservation(Reservation reservation);
        Task<Reservation?> GetReservation(int id);
        Task<List<Reservation>> GetReservations();
        Task UpdateReservation(Reservation reservation);
        Task DeleteReservation(int id);
        Task<List<Reservation>> GetReservationsByCustomer(int customerId);
    }
}
