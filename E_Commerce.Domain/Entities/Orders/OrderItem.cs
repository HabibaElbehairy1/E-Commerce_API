using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Domain.Entities.Orders
{
    public class OrderItem
    {
        public int Id { get; set; }

        public ProductItemOrdered Product { get; set; } = null!;

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;
    }
}
