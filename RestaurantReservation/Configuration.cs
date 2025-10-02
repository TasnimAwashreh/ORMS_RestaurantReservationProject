using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantReservation.Db;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Repositories;

namespace RestaurantReservation
{
    public static class Configuration
    {
        public static IServiceCollection AddConfiguration(this IServiceCollection services)
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            services.AddSingleton<IConfiguration>(config);
            return services;
        }

        public static IServiceCollection AddDbContext(this IServiceCollection services, IConfiguration config)
        {
            var conn = config.GetConnectionString("RestaurantReservationConn");
            services
                .AddDbContext<RestaurantReservationDbContext>(
                opt => opt.UseSqlServer(conn)
                .EnableSensitiveDataLogging()
                );

            return services;
        }
    }
}
