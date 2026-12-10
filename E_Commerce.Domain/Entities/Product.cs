using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace E_Commerce.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public string PictureUrl { get; private set; } = null!;
        public decimal Price { get; private set; }

        public Guid ProductBrandId { get; private set; }
        public ProductBrand ProductBrand { get; private set; } = null!;

        public Guid ProductTypeId { get; private set; }
        public ProductType ProductType { get; private set; } = null!;

        private Product() { }

        private Product(
            Guid id,
            string name,
            string description,
            string pictureUrl,
            decimal price,
            Guid productBrandId,
            Guid productTypeId
            ) : base(id)
        {
            Name = name;
            Description = description;
            PictureUrl = pictureUrl;
            Price = price;
            ProductBrandId = productBrandId;
            ProductTypeId = productTypeId;
        }

        public static Product Create(
            Guid id,
            string name,
            string description,
            string pictureUrl,
            decimal price,
            Guid productBrandId,
            Guid productTypeId)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id is required.", nameof(id));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.", nameof(name));
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description is required.", nameof(description));
            if (string.IsNullOrWhiteSpace(pictureUrl))
                throw new ArgumentException("Picture URL is required.", nameof(pictureUrl));
            if (price <= 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Price must be greater than zero.");
            if (productBrandId == Guid.Empty)
                throw new ArgumentException("Brand is required.", nameof(productBrandId));
            if (productTypeId == Guid.Empty)
                throw new ArgumentException("Type is required.", nameof(productTypeId));

            return new Product(id, name, description, pictureUrl, price, productBrandId, productTypeId);
        }

        public void Update(
            string name,
            string description,
            decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product Name");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Product Description");

            if (price <= 0)
                throw new ArgumentException("Product Price");

            Name = name;
            Description = description;
            Price = price;

            MarkAsUpdated();
        }

    }
}
