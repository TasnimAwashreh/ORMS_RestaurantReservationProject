using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantReservation.Db.Models.Entities
{
    public class Table
    {
        [Key]
        [Column("table_id")]
        public int TableId { get; set; }

        [Column("restaurant_id")]
        public int RestaurantId { get; set; }

        [Column("capacity")]
        public int Capacity { get; set; }

        public Restaurant Restaurant { get; set; }

        public List<Reservation> Reservations { get; set; }
    }
}
