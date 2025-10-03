using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

public class ReservationCustomerRestaurantViewModel
{
    [Column("reservation_id")]
    public int ReservationId { get; set; }

    [Column("table_id")]
    public int TableId { get; set; }

    [Column("reservation_date")]
    public DateTime ReservationDate { get; set; }

    [Column("party_size")]
    public int PartySize { get; set; }

    [Column("first_name")]
    public string FirstName { get; set; }

    [Column("last_name")]
    public string LastName { get; set; }

    [Column("name")]
    public string Name { get; set; }

    [Column("address")]
    public string Address { get; set; }

    [Column("opening_hours")]
    public string OpeningHours { get; set; }

    [Column("phone_number")]
    public string RestaurantPhoneNumber { get; set; }
}
