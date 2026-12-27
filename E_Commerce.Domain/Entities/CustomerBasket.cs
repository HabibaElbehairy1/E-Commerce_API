using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Domain.Entities
{
    public class CustomerBasket
    {
        public string Id { get; set; } = string.Empty;

        public ICollection<BasketItem> Items { get; set; }
            = new List<BasketItem>();

        public string? PaymentIntentId { get; set; }

        public string? ClientSecret { get; set; }
    }
}
