using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class RestaurantReservationViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE VIEW get_reservations_with_customers_and_restaurantinfo AS 
                SELECT 
                      r.reservation_id,
                      r.table_id,
                      r.reservation_date,
                      r.party_size,
                      c.first_name,
                      c.last_name,
                      c.PhoneNumber,
                      res.name,
                      res.address,
                      res.opening_hours,
                      res.phone_number
                FROM [dbo].[Reservations] r
                JOIN [dbo].[Customers] c
                  ON r.customer_id = c.customer_id
                JOIN [dbo].[Restaurants] res
                  ON r.restaurant_id = res.restaurant_id
            ");

            migrationBuilder.Sql(@"
                CREATE VIEW get_restaurants_with_their_employees AS 
                SELECT 
                       e.employee_id,
                       e.first_name,
                       e.last_name,
                       e.position,
                       r.restaurant_id,
                       r.name,
                       r.address,
                       r.opening_hours,
                       r.phone_number
                FROM [dbo].[Employees] e
                JOIN [dbo].[Restaurants] r
                  ON e.restaurant_id = r.restaurant_id
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS get_reservations_with_customers_and_restaurantinfo");
            migrationBuilder.Sql("DROP VIEW IF EXISTS get_restaurants_with_their_employees");
        }
    }
}
