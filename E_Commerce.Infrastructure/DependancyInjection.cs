using E_Commerce.Application.Interfaces;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Data.Seeding;
using E_Commerce.Infrastructure.Repositories;
using E_Commerce.Infrastructure.Services;
using E_Commerce.Infrastructure.UnitOfWorks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;


namespace E_Commerce.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services ,IConfiguration config) 
        {
            services.AddDbContext<StoreDbContext>(Options =>
            {
                Options.UseSqlServer(config.GetConnectionString("DefaultConnection"))
                        .EnableSensitiveDataLogging();
            });
            var redisConnection =
            config.GetConnectionString("Redis")
            ?? throw new InvalidOperationException(
                "Redis connection string is missing.");

            services.AddSingleton<IConnectionMultiplexer>(
                _ => ConnectionMultiplexer.Connect(redisConnection));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IBasketRepository, BasketRepository>();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IDataSeeder, ProductBrandSeeder>();
            services.AddScoped<IDataSeeder, ProductTypeSeeder>();
            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<DatabaseSeeder>();
            return services;
        }
    }
}
