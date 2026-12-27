using AutoMapper;
using E_Commerce.Application.Authentication;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.DTOs.Payments;
using E_Commerce.Application.DTOs.Users;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Enums;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Infrastructure.Data;
using Microsoft.Extensions.Options;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly StripeOptions _stripeOptions;

        public PaymentService(
            IBasketRepository basketRepository,
            IOrderRepository orderRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IOptions<StripeOptions> stripeOptions)
        {
            _basketRepository = basketRepository;
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _stripeOptions = stripeOptions.Value;

            StripeConfiguration.ApiKey = _stripeOptions.SecretKey;
        }

        public async Task<PaymentIntentResponse> CreateOrUpdatePaymentIntentAsync(
            string basketId,
            string userEmail,
            int deliveryMethodId,
            AddressDto shippingAddress)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket is null || !basket.Items.Any())
                throw new InvalidOperationException("Basket is empty or not found.");

            var deliveryMethod = await _orderRepository.GetDeliveryMethodByIdAsync(deliveryMethodId);
            if (deliveryMethod is null)
                throw new InvalidOperationException("Delivery method not found.");

            var subTotal = basket.Items.Sum(i => i.Price * i.Quantity);
            var total = subTotal + deliveryMethod.Price;
            var amountInCents = (long)(total * 100m);

            var service = new PaymentIntentService();
            PaymentIntent intent;

            var metadata = new Dictionary<string, string>
            {
                { "basketId", basketId },
                { "userEmail", userEmail },
                { "deliveryMethodId", deliveryMethodId.ToString() },
                { "shippingFirstName", shippingAddress.FirstName },
                { "shippingLastName", shippingAddress.LastName },
                { "shippingStreet", shippingAddress.Street },
                { "shippingCity", shippingAddress.City },
                { "shippingCountry", shippingAddress.Country }
            };

            if (!string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var updateOptions = new PaymentIntentUpdateOptions
                {
                    Amount = amountInCents,
                    Currency = "usd",
                    Metadata = metadata
                };
                intent = await service.UpdateAsync(basket.PaymentIntentId, updateOptions);
            }
            else
            {
                var createOptions = new PaymentIntentCreateOptions
                {
                    Amount = amountInCents,
                    Currency = "usd",
                    Metadata = metadata,
                    AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                    {
                        Enabled = true
                    }
                };
                intent = await service.CreateAsync(createOptions);
            }

            basket.PaymentIntentId = intent.Id;
            basket.ClientSecret = intent.ClientSecret;

            await _basketRepository.CreateOrUpdateBasketAsync(basket, TimeSpan.FromDays(30));

            return new PaymentIntentResponse(intent.ClientSecret, intent.Id);
        }

        public async Task<OrderResponse?> HandlePaymentWebhookAsync(string payload, string signature)
        {
            Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    payload,
                    signature,
                    _stripeOptions.WebhookSecret);
            }
            catch (StripeException)
            {
                return null;
            }

            if (stripeEvent.Type != "payment_intent.succeeded" &&
                stripeEvent.Type != "payment_intent.payment_failed")
            {
                return null;
            }

            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
            if (paymentIntent is null)
                return null;

            var metadata = paymentIntent.Metadata;
            var basketId = metadata.GetValueOrDefault("basketId");
            var userEmail = metadata.GetValueOrDefault("userEmail");
            var deliveryMethodIdStr = metadata.GetValueOrDefault("deliveryMethodId");

            if (string.IsNullOrEmpty(basketId) ||
                string.IsNullOrEmpty(userEmail) ||
                string.IsNullOrEmpty(deliveryMethodIdStr))
            {
                return null;
            }

            if (!int.TryParse(deliveryMethodIdStr, out var deliveryMethodId))
                return null;

            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket is null || !basket.Items.Any())
                return null;

            var deliveryMethod = await _orderRepository.GetDeliveryMethodByIdAsync(deliveryMethodId);
            if (deliveryMethod is null)
                return null;

            var orderItems = basket.Items.Select(item => new OrderItem
            {
                Product = new ProductItemOrdered(
                    BitConverter.ToInt32(item.Id.ToByteArray(), 0),
                    item.Name,
                    item.PictureUrl
                ),
                Price = item.Price,
                Quantity = item.Quantity
            }).ToList();

            var subTotal = orderItems.Sum(i => i.Price * i.Quantity);
            var status = stripeEvent.Type == "payment_intent.succeeded"
                ? OrderStatus.PaymentReceived
                : OrderStatus.PaymentFailed;

            var order = new Order
            {
                UserEmail = userEmail,
                PaymentIntentId = paymentIntent.Id,
                ShippingAddress = new OrderAddress(
                    metadata.GetValueOrDefault("shippingFirstName", string.Empty),
                    metadata.GetValueOrDefault("shippingLastName", string.Empty),
                    metadata.GetValueOrDefault("shippingStreet", string.Empty),
                    metadata.GetValueOrDefault("shippingCity", string.Empty),
                    metadata.GetValueOrDefault("shippingCountry", string.Empty)),
                DeliveryMethodId = deliveryMethodId,
                DeliveryMethod = deliveryMethod,
                Items = orderItems,
                SubTotal = subTotal,
                Status = status
            };

            await _orderRepository.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            await _basketRepository.DeleteBasketAsync(basketId);

            return _mapper.Map<OrderResponse>(order);
        }
    }
}
