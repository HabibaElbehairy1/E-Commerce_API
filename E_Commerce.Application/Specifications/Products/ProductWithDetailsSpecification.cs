using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Specifications.Products
{
    public class ProductWithDetailsSpecification : BaseSpecification<Product>
    {
        public ProductWithDetailsSpecification(Guid id) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }
    }
}
