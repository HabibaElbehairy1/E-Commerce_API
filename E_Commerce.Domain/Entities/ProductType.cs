using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Domain.Entities
{
    public class ProductType : BaseEntity
    {
        public string Name { get; private set; } = null!;
        public ICollection<Product> Products { get; private set; } = [];


        private ProductType() { }
        private ProductType(Guid id, string name) : base(id)
        {
            Name = name;
        }

        public static ProductType Create(Guid id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Brand name is required", nameof(id));

            return new ProductType(id, name);
        }
    }
}
