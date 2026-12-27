using E_Commerce.Application.Authentication;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities.Users;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Data.Seeding;
using E_Commerce.Infrastructure.Repositories;
using E_Commerce.Infrastructure.Services;
using E_Commerce.Infrastructure.UnitOfWorks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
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

            services.Configure<JwtOptions>(config.GetSection("JwtOptions"));
            services.Configure<StripeOptions>(config.GetSection("Stripe"));
            services.AddSingleton<IConnectionMultiplexer>(
                _ => ConnectionMultiplexer.Connect(redisConnection));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IBasketRepository, BasketRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IDataSeeder, ProductBrandSeeder>();
            services.AddScoped<IDataSeeder, ProductTypeSeeder>();
            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<DatabaseSeeder>();
            services
                    .AddIdentityCore<ApplicationUser>(options =>
                    {
                        options.User.RequireUniqueEmail = true;

                        options.Password.RequiredLength = 8;
                        options.Password.RequireDigit = true;
                        options.Password.RequireUppercase = true;
                        options.Password.RequireLowercase = true;
                        options.Password.RequireNonAlphanumeric = false;
                    })
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<StoreDbContext>();
            return services;
        }
    }
}
