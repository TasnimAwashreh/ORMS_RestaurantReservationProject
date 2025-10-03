using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantReservation.Db.Models.ViewModels
{
    public class EmployeeRestaurantViewModel
    {
        //Employee
        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Column("first_name")]
        public string FirstName { get; set; }

        [Column("last_name")]
        public string LastName { get; set; }

        [Column("position")]
        public string Position { get; set; }

        //Restaurant
        [Column("restaurant_id")]
        public int RestaurantId { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("address")]
        public string Address { get; set; }

        [Column("opening_hours")]
        public string OpeningHours { get; set; }

        [Column("phone_number")]
        public string PhoneNumber { get; set; }
    }
}
