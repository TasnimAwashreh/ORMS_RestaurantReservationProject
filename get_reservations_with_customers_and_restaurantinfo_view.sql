USE [RestaurantReservationCore]
GO

CREATE VIEW get_reservations_with_customers_and_restaurantinfo AS 
    SELECT [reservation_id]
          ,[table_id]
          ,[reservation_date]
          ,[party_size]
          , c.first_name
          , c.last_name
          , c.PhoneNumber
          , r.name
          , r.address
          , r.opening_hours
          , r.phone_number
      FROM [dbo].[Reservations]
      JOIN Customers AS c
      ON [Reservations].customer_id = c.customer_id
      JOIN Restaurants AS r
      ON [Reservations].restaurant_id = r.restaurant_id
GO


