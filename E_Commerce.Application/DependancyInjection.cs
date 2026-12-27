using E_Commerce.Application.Authentication;
using E_Commerce.Application.Interfaces;
using E_Commerce.Application.Mapping;
using E_Commerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services ) 
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<ITypeService, TypeService>();
            services.AddScoped<IBasketService, BasketService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddAutoMapper(m => m.AddProfile(new MappingProfile()));

            return services;
        }
    }
}
