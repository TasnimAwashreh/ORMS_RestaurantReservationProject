using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantReservation.Db.Models.Entities
{
    public class Restaurant
    {
        [Key]
        [Column("restaurant_id")]
        public int RestaurantId { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("address")]
        public string Address { get; set; }

        [Column("phone_number")]
        public string PhoneNumber { get; set; }

        [Column("opening_hours")]
        public string OpeningHours { get; set; }

        public List<Employee> Employees { get; set; }
        public List<Reservation> Reservations { get; set; }
        public List<Table> Tables { get; set; }
        public List<MenuItem> MenuItems { get; set; }
    }
}
