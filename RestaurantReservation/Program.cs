using Microsoft.Extensions.DependencyInjection;
using RestaurantReservation.App;
using RestaurantReservation.Db.Context;

namespace RestaurantReservation
{
    public class Program
    {

        public static async Task Main(string[] args)
        {
            var serviceCollection = new ServiceCollection();
            serviceCollection
                .AddConfiguration()
                .AddRepos();

            var serviceProvider = serviceCollection.BuildServiceProvider();
            var config = serviceProvider.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();

            serviceCollection.AddDbContext(config);
            serviceProvider = serviceCollection.BuildServiceProvider();
            using (var context = serviceProvider.GetRequiredService<RestaurantReservationDbContext>())
            {
                DBSeeder.SeedDB(context);
                await run(serviceProvider);
            }
            
        }

        public static async Task run(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var printer = scope.ServiceProvider.GetRequiredService<Printer>();

            await printer.ListManagers();
            divider();
            await printer.GetReservationsByCustomer(3);
            divider();
            await printer.ListOrdersAndMenuItems(3);
            divider();
            await printer.ListOrderedMenuItems(2);
            divider();
            await printer.CalculateAverageOrderAmount(3);
            divider();
            await printer.ListsAllReservationsWithCustomerRestaurant();
            divider();
            await printer.ListAllEmployeesWithRestaurants();
            divider();
            await printer.CalculateTotalRevenueGeneratedByRestaurant(1);
            divider();
            await printer.ListCustomersOfReservationsWithGreaterPartySize(6);
        }

        public static void divider()
        {
            Console.WriteLine("_________________________________________________________________________");
        }
    }
}
