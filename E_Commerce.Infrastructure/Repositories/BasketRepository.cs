using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace E_Commerce.Infrastructure.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;

        public BasketRepository(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId)
        {
            var data = await _database.StringGetAsync(GetBasketKey(basketId));

            if (data.IsNullOrEmpty)
                return null;

            return JsonSerializer.Deserialize<CustomerBasket>(data.ToString());
        }

        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan ttl)
        {
            var serializedBasket =JsonSerializer.Serialize(basket);

            var created = await _database.StringSetAsync(
                GetBasketKey(basket.Id),
                serializedBasket,
                ttl);

            return created ? basket : null;
        }

        public async Task<bool> DeleteBasketAsync(string basketId)
        {
            return await _database.KeyDeleteAsync(
                GetBasketKey(basketId));
        }

        private static string GetBasketKey(string basketId)
        {
            return $"basket:{basketId}";
        }

    }
}
