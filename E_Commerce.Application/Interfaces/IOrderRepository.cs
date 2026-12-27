using E_Commerce.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetOrderByIdAsync(int id);

        Task<IReadOnlyList<Order>> GetOrdersByUserEmailAsync(string userEmail);

        Task AddAsync(Order order);

        Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync();

        Task<DeliveryMethod?> GetDeliveryMethodByIdAsync(int id);
    }
}
