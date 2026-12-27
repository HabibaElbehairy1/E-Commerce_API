using E_Commerce.Application.DTOs.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateOrderAsync(
            string userEmail,
            CreateOrderRequest request);

        Task<IReadOnlyList<OrderResponse>> GetOrdersForUserAsync(
            string userEmail);

        Task<OrderResponse?> GetOrderByIdAsync(
            int orderId,
            string userEmail);

        Task<IReadOnlyList<DeliveryMethodDto>> GetDeliveryMethodsAsync();
    }
}
