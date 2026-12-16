using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Specifications.Products
{
    public class ProductsWithDetailsSpecification : BaseSpecification<Product>
    {
        public ProductsWithDetailsSpecification()
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }
    }
}
