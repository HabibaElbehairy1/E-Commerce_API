using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.DTOs.Payments;
using E_Commerce.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentIntentResponse> CreateOrUpdatePaymentIntentAsync(
            string basketId,
            string userEmail,
            int deliveryMethodId,
            AddressDto shippingAddress);

        Task<OrderResponse?> HandlePaymentWebhookAsync(
            string payload,
            string signature);
    }
}
