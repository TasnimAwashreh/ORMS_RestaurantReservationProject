using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantReservation.App;
using RestaurantReservation.Db.Context;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Repositories;
using System.Runtime.CompilerServices;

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

        public static IServiceCollection AddRepos(this IServiceCollection services)
        {
            services
                .AddScoped<IRestaurantRepo, RestaurantRepo>()
                .AddScoped<IEmployeeRepo, EmployeeRepo>()
                .AddScoped<ICustomerRepo, CustomerRepo>()
                .AddScoped<ITableRepo, TableRepo>()
                .AddScoped<IMenuItemRepo, MenuItemRepo>()
                .AddScoped<IReservationRepo, ReservationRepo>()
                .AddScoped<IOrderRepo, OrderRepo>()
                .AddScoped<IOrderItemRepo, OrderItemRepo>()
                .AddScoped<IViewModelRepo, ViewModelRepo>()

                .AddScoped<Printer>();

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
