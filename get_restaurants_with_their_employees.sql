USE [RestaurantReservationCore]
GO

CREATE VIEW get_restaurants_with_their_employees AS 
    SELECT 
           [employee_id]
          ,[first_name]
          ,[last_name]
          ,[position]
          , r.restaurant_id
          , r.name
          , r.address
          , r.opening_hours
          , r.phone_number
      FROM [dbo].[Employees]
      JOIN Restaurants AS r
      ON [Employees].restaurant_id = r.restaurant_id
GO


