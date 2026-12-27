using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly StoreDbContext _dbContext;

        public OrderRepository(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await _dbContext.Orders
                .Include(o => o.DeliveryMethod)
                .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IReadOnlyList<Order>> GetOrdersByUserEmailAsync(string userEmail)
        {
            return await _dbContext.Orders
                .Include(o => o.DeliveryMethod)
                .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserEmail == userEmail)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public Task AddAsync(Order order)
        {
            _dbContext.Orders.Add(order);
            return Task.CompletedTask;
        }

        public async Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync()
        {
            return await _dbContext.DeliveryMethods.ToListAsync();
        }

        public async Task<DeliveryMethod?> GetDeliveryMethodByIdAsync(int id)
        {
            return await _dbContext.DeliveryMethods.FindAsync(id);
        }
    }
}
