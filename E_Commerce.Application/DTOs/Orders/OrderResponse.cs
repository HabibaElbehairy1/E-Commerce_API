using E_Commerce.Application.DTOs.Users;
using E_Commerce.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Orders
{
    public record OrderResponse(
        int Id,
        string UserEmail,
        DateTimeOffset OrderDate,
        OrderStatus Status,
        AddressDto ShippingAddress,
        string DeliveryMethod,
        decimal SubTotal,
        decimal Total,
        IReadOnlyList<OrderItemDto> Items
    );
}
