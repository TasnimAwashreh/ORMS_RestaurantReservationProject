using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.App
{
    public class Printer
    {
        private IEmployeeRepo _employees;
        private ICustomerRepo _customers;
        private IMenuItemRepo _menuItems;
        private IOrderItemRepo _orderItems;
        private IOrderRepo _orders;
        private IReservationRepo _reservations;
        private IRestaurantRepo _restaurants;

        public Printer(IEmployeeRepo employees, ICustomerRepo customers, 
            IMenuItemRepo menuItems, IOrderItemRepo orderItems, 
            IOrderRepo orders, IReservationRepo reservations, 
            IRestaurantRepo restaurants)
        {
            _employees = employees;
            _customers = customers;
            _menuItems = menuItems;
            _orderItems = orderItems;
            _orders = orders;
            _reservations = reservations;
            _restaurants = restaurants;
        }

        public async Task ListManagers()
        {
            List<Employee> employees = await _employees.ListEmployeesByPosition("Manager");
            Console.WriteLine("\n 1) List of Managers: ");
            foreach (var employee in employees)
            {
                Console.WriteLine($"Manager {employee.FirstName} {employee.LastName}");
            }
        }

        public async Task GetReservationsByCustomer(int customerId)
        {
            List<Reservation> reservations = await _reservations.GetReservationsByCustomer(customerId);
            Console.WriteLine($"\n 2) Reservations by CustomerId: {customerId}");
            foreach (var reservation in reservations)
                Console.WriteLine($"Reservation {reservation.ReservationId}: " +
                    $"Table: {reservation.TableId}, Time {reservation.ReservationDate}, Party Size: {reservation.PartySize}");
        }

        public async Task ListOrdersAndMenuItems(int reservationId)
        {
            List<Order> orders = await _orders.GetOrdersByReservationIdIncludeMenuItems(reservationId);
            Console.WriteLine($"\n 3) Orders and MenuItems by Reservation Id {reservationId}");
            foreach(var order in orders)
            {
                foreach(var orderItem in order.OrderItems)
                    Console.WriteLine($"Order #{order.OrderId}: OrderItem:{orderItem.MenuItem.Name}, Quantity: {orderItem.Quantity}, Price: {orderItem.MenuItem.Price}");
            }
        }

        public async Task ListOrderedMenuItems(int reservationId)
        {
            List<MenuItem> menuItems = await _menuItems.ListMenuItemsByReservationId(reservationId);
            Console.WriteLine($"\n 4) Menu Items ordered by Reservation Id {reservationId}");
            foreach(var menuItem in menuItems)
            {
                Console.WriteLine($"MenuItem Id#{menuItem.ItemId} : Item Name: {menuItem.Name}, Price: {menuItem.Price} ");
            }
        }

        public async Task CalculateAverageOrderAmount(int employeeId)
        {
            var totalAmount = await _orders.CalculateAverageOrderAmount(employeeId);
            Console.WriteLine($"\n 5) Average order amount for employee with Id {employeeId}: {totalAmount}");
        }
    }
}                      