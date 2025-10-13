using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class RestaurantReservationFunctions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScalarFloats",
                columns: table => new
                {
                    Value = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.Sql(@"
                CREATE FUNCTION CalculateTotalRestaurantRevenue(@restaurantId INT)
                RETURNS FLOAT
                AS
                BEGIN
                    RETURN (
                        SELECT SUM(oi.Quantity * mi.Price)
                        FROM Reservations rev
                        JOIN Orders o ON rev.reservation_id = o.reservation_id
                        JOIN OrderItems oi ON o.order_id = oi.order_id
                        JOIN MenuItems mi ON oi.item_id = mi.item_id
                        WHERE rev.restaurant_id = @restaurantId
                    )
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS CalculateTotalRestaurantRevenue");
            migrationBuilder.DropTable(
                    name: "ScalarFloats");
        }
    }
}
