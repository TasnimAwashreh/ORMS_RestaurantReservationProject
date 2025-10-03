USE [RestaurantReservationCore]
GO

CREATE FUNCTION CalculateTotalRestaurantRevenue(@restaurantId INT)
RETURNS FLOAT
AS
BEGIN
    RETURN (
        SELECT SUM(oi.Quantity * mi.Price)
        FROM Reservations rev
        JOIN Orders o
        ON rev.reservation_id = o.reservation_id
        JOIN OrderItems oi 
        ON o.order_id = oi.order_id
        JOIN MenuItems mi 
        ON oi.item_id = mi.item_id
        WHERE rev.restaurant_id = @restaurantId
    )
END

GO


