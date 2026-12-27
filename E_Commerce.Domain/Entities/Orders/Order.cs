using E_Commerce.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Domain.Entities.Orders
{
    public class Order
    {
        public int Id { get; set; }

        public string UserEmail { get; set; } = string.Empty;

        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public OrderAddress ShippingAddress { get; set; } = null!;

        public int DeliveryMethodId { get; set; }

        public DeliveryMethod DeliveryMethod { get; set; } = null!;

        public string? PaymentIntentId { get; set; }

        public ICollection<OrderItem> Items { get; set; }
            = new List<OrderItem>();

        public decimal SubTotal { get; set; }

        public decimal GetTotal()
        {
            return SubTotal + DeliveryMethod.Price;
        }
    }
}
