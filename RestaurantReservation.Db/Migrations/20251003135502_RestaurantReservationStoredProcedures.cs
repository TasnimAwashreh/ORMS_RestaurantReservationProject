using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class RestaurantReservationStoredProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE GetCustomersByPartySize
                    @MinPartySize INT
                AS
                BEGIN
                    SELECT c.customer_id, c.first_name, c.last_name, c.email, c.PhoneNumber
                    FROM Customers c
                    JOIN Reservations r ON c.customer_id = r.customer_id
                    WHERE r.party_size > @MinPartySize
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS FindCustomersByPartySize");
        }
    }
}
