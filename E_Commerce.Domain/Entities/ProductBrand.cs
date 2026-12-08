using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Domain.Entities
{
    public class ProductBrand : BaseEntity
    {
        public string Name { get; private set; } = null!;
        public ICollection<Product> Products { get; private set; } = [];


        private ProductBrand() { }
        private ProductBrand(Guid id, string name) : base(id)
        {
            Name = name;
        }

        public static ProductBrand Create(Guid id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Brand name is required" , nameof(id));

            return new ProductBrand(id, name);
        }

        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Brand name is required");

            Name = newName;
            MarkAsUpdated();
        }

    }
}
