using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Domain.Entities.Orders
{
    public class DeliveryMethod
    {
        public int Id { get; set; }

        public string ShortName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string DeliveryTime { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }
}
