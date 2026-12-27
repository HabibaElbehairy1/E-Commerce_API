using AutoMapper;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities.Enums;
using E_Commerce.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(
            IOrderRepository orderRepository,
            IBasketRepository basketRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _orderRepository = orderRepository;
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<OrderResponse> CreateOrderAsync(
            string userEmail,
            CreateOrderRequest request)
        {
            var basket = await _basketRepository.GetBasketAsync(request.BasketId);
            if (basket is null || !basket.Items.Any())
                throw new InvalidOperationException("Basket is empty or not found.");

            var deliveryMethod = await _orderRepository.GetDeliveryMethodByIdAsync(request.DeliveryMethodId);
            if (deliveryMethod is null)
                throw new InvalidOperationException("Delivery method not found.");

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

            var order = new Order
            {
                UserEmail = userEmail,
                ShippingAddress = new OrderAddress(
                    request.ShippingAddress.FirstName,
                    request.ShippingAddress.LastName,
                    request.ShippingAddress.Street,
                    request.ShippingAddress.City,
                    request.ShippingAddress.Country),
                DeliveryMethodId = deliveryMethod.Id,
                DeliveryMethod = deliveryMethod,
                Items = orderItems,
                SubTotal = subTotal,
                Status = OrderStatus.Pending
            };

            await _orderRepository.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<OrderResponse>(order);
        }

        public async Task<IReadOnlyList<OrderResponse>> GetOrdersForUserAsync(string userEmail)
        {
            var orders = await _orderRepository.GetOrdersByUserEmailAsync(userEmail);
            return _mapper.Map<IReadOnlyList<OrderResponse>>(orders);
        }

        public async Task<OrderResponse?> GetOrderByIdAsync(int orderId, string userEmail)
        {
            var order = await _orderRepository.GetOrderByIdAsync(orderId);
            if (order is null || order.UserEmail != userEmail)
                return null;

            return _mapper.Map<OrderResponse>(order);
        }

        public async Task<IReadOnlyList<DeliveryMethodDto>> GetDeliveryMethodsAsync()
        {
            var deliveryMethods = await _orderRepository.GetDeliveryMethodsAsync();
            return _mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliveryMethods);
        }
    }
}
