using Microsoft.Extensions.DependencyInjection;
using RestaurantReservation.App;
using RestaurantReservation.Db;

namespace RestaurantReservation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddConfiguration();

            var serviceProvider = serviceCollection.BuildServiceProvider();
            var config = serviceProvider.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();

            serviceCollection.AddDbContext(config);
            using (var context = serviceProvider.GetRequiredService<RestaurantReservationDbContext>())
            {
                DBSeeder.SeedDB(context);
            }
            
        }
    }
}
