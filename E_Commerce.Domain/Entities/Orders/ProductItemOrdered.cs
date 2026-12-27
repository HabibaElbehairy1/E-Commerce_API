using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Domain.Entities.Orders
{
    public class ProductItemOrdered
    {
        public ProductItemOrdered()
        {
        }

        public ProductItemOrdered(
            int productId,
            string productName,
            string pictureUrl)
        {
            ProductId = productId;
            ProductName = productName;
            PictureUrl = pictureUrl;
        }

        public int ProductId { get; private set; }

        public string ProductName { get; private set; } = string.Empty;

        public string PictureUrl { get; private set; } = string.Empty;
    }
}
