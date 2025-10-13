using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models.Entities;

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
        private IViewModelRepo _viewModel;

        public Printer(IEmployeeRepo employees, ICustomerRepo customers, IMenuItemRepo menuItems, 
            IOrderItemRepo orderItems, IOrderRepo orders, IReservationRepo reservations, 
            IRestaurantRepo restaurants, IViewModelRepo viewModel)
        {
            _employees = employees;
            _customers = customers;
            _menuItems = menuItems;
            _orderItems = orderItems;
            _orders = orders;
            _reservations = reservations;
            _restaurants = restaurants;
            _viewModel = viewModel;
        }

        public async Task ListManagers()
        {
            List<Employee> employees = await _employees.ListEmployeesByPosition("Manager");
            Console.WriteLine("\n 1) List of Managers:  \n");
            foreach (var employee in employees)
            {
                Console.WriteLine($"Manager {employee.FirstName} {employee.LastName}");
            }
        }

        public async Task GetReservationsByCustomer(int customerId)
        {
            List<Reservation> reservations = await _reservations.GetReservationsByCustomer(customerId);
            Console.WriteLine($"\n 2) Reservations by CustomerId: {customerId}  \n");
            foreach (var reservation in reservations)
                Console.WriteLine($"Reservation {reservation.ReservationId}: " +
                    $"Table: {reservation.TableId}, Time {reservation.ReservationDate}, Party Size: {reservation.PartySize}");
        }

        public async Task ListOrdersAndMenuItems(int reservationId)
        {
            List<Order> orders = await _orders.GetOrdersByReservationIdIncludeMenuItems(reservationId);
            Console.WriteLine($"\n 3) Orders and MenuItems by Reservation Id {reservationId}  \n");
            foreach(var order in orders)
            {
                foreach(var orderItem in order.OrderItems)
                    Console.WriteLine($"Order #{order.OrderId}: OrderItem:{orderItem.MenuItem.Name}, Quantity: {orderItem.Quantity}, Price: {orderItem.MenuItem.Price}");
            }
        }

        public async Task ListOrderedMenuItems(int reservationId)
        {
            List<MenuItem> menuItems = await _menuItems.ListMenuItemsByReservationId(reservationId);
            Console.WriteLine($"\n 4) Menu Items ordered by Reservation Id {reservationId}  \n");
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

        public async Task ListsAllReservationsWithCustomerRestaurant()
        {
            var res  = await _viewModel.GetReservationsWithCustomersAndRestaurants();
            Console.WriteLine("11a) Use EF Core to query a database view that lists all the reservations with their associated customer and restaurant information. \n");
            foreach (var line in res)
            {

                Console.WriteLine($"Reservation: {line.ReservationId}, " +
                    $"Date: {line.ReservationDate}, Table {line.TableId} for party {line.PartySize} \n" +
                    $"Customer: {line.FirstName} {line.LastName} \n" +
                    $"Restaurant: {line.Name} at location {line.Address}. Opening Hours: {line.OpeningHours}, Phone: {line.RestaurantPhoneNumber} \n\n");
            }
        }

        public async Task ListAllEmployeesWithRestaurants()
        {
            Console.WriteLine("11b) Generate a query that retrieves employees with their respective restaurant details from a database view. \n");
            var res = await _viewModel.GetEmployeesWithRestaurants();
            foreach(var line in res)
            {
                Console.WriteLine($"{line.Position} {line.FirstName} {line.LastName} works at {line.Name} on {line.Address}");
            }
        }

        public async Task CalculateTotalRevenueGeneratedByRestaurant(int restaurantId)
        {
            var res = await _restaurants.CalculateTotalRestaurantRevenue(restaurantId);
            Console.WriteLine($"12) Total Restaurant Revenue for Restaurant with Id #{restaurantId}: {res}");
        }

        public async Task ListCustomersOfReservationsWithGreaterPartySize(int partySize)
        {
            var res = await _customers.FindCustomersByPartySize(partySize);
            Console.WriteLine($"13) Total Restaurant Revenue: {res}");
        }
    }
}                      