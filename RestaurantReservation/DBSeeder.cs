using RestaurantReservation.Db.Context;
using RestaurantReservation.Db.Models.Entities;

namespace RestaurantReservation.App
{
    public static class DBSeeder
    {
        public static void SeedDB(RestaurantReservationDbContext context)
        {
            if (context.Restaurants.Any())
                return;

            var restaurants = new List<Restaurant>
            {
                new() { Name = "Tess's Bistro", Address = "123 Main St", PhoneNumber = "555-1234", OpeningHours = "09:00-22:00" },
                new() { Name = "Sunny Cafe", Address = "456 Oak Ave", PhoneNumber = "555-2345", OpeningHours = "07:00-20:00" },
                new() { Name = "Moonlight Diner", Address = "789 Pine Rd", PhoneNumber = "555-3456", OpeningHours = "08:00-23:00" },
                new() { Name = "Starry Night Grill", Address = "321 Elm St", PhoneNumber = "555-4567", OpeningHours = "11:00-23:00" },
                new() { Name = "Cozy Corner", Address = "654 Maple Ave", PhoneNumber = "555-5678", OpeningHours = "10:00-21:00" }
            };

            var customers = new List<Customer>
            {
                new() { FirstName = "Liam", LastName = "Williams", Email = "liam.w@example.com", PhoneNumber = "555-1010" },
                new() { FirstName = "Emma", LastName = "Davis", Email = "emma.d@example.com", PhoneNumber = "555-2020" },
                new() { FirstName = "Noah", LastName = "Miller", Email = "noah.m@example.com", PhoneNumber = "555-3030" },
                new() { FirstName = "Olivia", LastName = "Wilson", Email = "olivia.w@example.com", PhoneNumber = "555-4040" },
                new() { FirstName = "Ethan", LastName = "Moore", Email = "ethan.m@example.com", PhoneNumber = "555-5050" }
            };

            var employees = new List<Employee>
            {
                new() { FirstName = "Alice", LastName = "Johnson", Position = "Chef", Restaurant = restaurants[0] },
                new() { FirstName = "Bob", LastName = "Smith", Position = "Waiter", Restaurant = restaurants[0] },
                new() { FirstName = "Charlie", LastName = "Brown", Position = "Host", Restaurant = restaurants[0] },
                new() { FirstName = "Diana", LastName = "Lee", Position = "Manager", Restaurant = restaurants[0] },
                new() { FirstName = "Ethan", LastName = "Clark", Position = "Bartender", Restaurant = restaurants[0] }
            };

            var tables = new List<Table>
            {
                new() { Capacity = 2, Restaurant = restaurants[0] },
                new() { Capacity = 4, Restaurant = restaurants[0] },
                new() { Capacity = 6, Restaurant = restaurants[0] },
                new() { Capacity = 8, Restaurant = restaurants[0] },
                new() { Capacity = 10, Restaurant = restaurants[0] }
            };

            var menuItems = new List<MenuItem>
            {
                new() { Name = "Margherita Pizza", Description = "Classic cheese pizza", Price = 10.5f, Restaurant = restaurants[0] },
                new() { Name = "Caesar Salad", Description = "Fresh romaine with Caesar dressing", Price = 8f, Restaurant = restaurants[0] },
                new() { Name = "Spaghetti Bolognese", Description = "Pasta with meat sauce", Price = 12f, Restaurant = restaurants[0] },
                new() { Name = "Grilled Salmon", Description = "Salmon with veggies", Price = 15f, Restaurant = restaurants[0] },
                new() { Name = "Chocolate Cake", Description = "Rich chocolate dessert", Price = 6f, Restaurant = restaurants[0] }
            };

            var reservations = new List<Reservation>
            {
                new() { Customer = customers[0], Restaurant = restaurants[0], Table = tables[0], ReservationDate = DateTime.Now.AddDays(1), PartySize = 2 },
                new() { Customer = customers[1], Restaurant = restaurants[0], Table = tables[1], ReservationDate = DateTime.Now.AddDays(2), PartySize = 4 },
                new() { Customer = customers[2], Restaurant = restaurants[0], Table = tables[2], ReservationDate = DateTime.Now.AddDays(3), PartySize = 6 },
                new() { Customer = customers[3], Restaurant = restaurants[0], Table = tables[3], ReservationDate = DateTime.Now.AddDays(4), PartySize = 8 },
                new() { Customer = customers[4], Restaurant = restaurants[0], Table = tables[4], ReservationDate = DateTime.Now.AddDays(5), PartySize = 10 }
            };

            var orders = new List<Order>
            {
                new() { Reservation = reservations[0], Employee = employees[1], OrderDate = DateTime.Now, TotalAmount = 25f },
                new() { Reservation = reservations[1], Employee = employees[2], OrderDate = DateTime.Now, TotalAmount = 40f },
                new() { Reservation = reservations[2], Employee = employees[3], OrderDate = DateTime.Now, TotalAmount = 60f },
                new() { Reservation = reservations[3], Employee = employees[4], OrderDate = DateTime.Now, TotalAmount = 80f },
                new() { Reservation = reservations[4], Employee = employees[0], OrderDate = DateTime.Now, TotalAmount = 100f }
            };

            var orderItems = new List<OrderItem>
            {
                new() { Order = orders[0], MenuItem = menuItems[0], Quantity = 1 },
                new() { Order = orders[0], MenuItem = menuItems[1], Quantity = 1 },
                new() { Order = orders[1], MenuItem = menuItems[2], Quantity = 2 },
                new() { Order = orders[2], MenuItem = menuItems[3], Quantity = 3 },
                new() { Order = orders[3], MenuItem = menuItems[4], Quantity = 1 }
            };

            context.Restaurants.AddRange(restaurants);
            context.Customers.AddRange(customers);
            context.Employees.AddRange(employees);
            context.Tables.AddRange(tables);
            context.MenuItems.AddRange(menuItems);
            context.Reservations.AddRange(reservations);
            context.Orders.AddRange(orders);
            context.OrderItems.AddRange(orderItems);

            context.SaveChanges();
        }
    }
}
