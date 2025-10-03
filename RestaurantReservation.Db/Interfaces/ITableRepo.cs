using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.Db.Interfaces
{
    public interface ITableRepo
    {
        Task AddTable(Table table);
        Task<Table?> GetTable(int id);
        Task<List<Table>> GetTables();
        Task UpdateTable(Table table);
        Task DeleteTable(int id);
    }
}
