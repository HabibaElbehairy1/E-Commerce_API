using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace E_Commerce.Application.Specifications.Products
{
    public class ProductsFilterSpecification : BaseSpecification<Product>
    {
        public ProductsFilterSpecification(ProductFilterParams filter)
            : base(BuildCriteria(filter))
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }

        private static Expression<Func<Product, bool>> BuildCriteria(
            ProductFilterParams filter)
        {
            var brandId = filter.BrandId;
            var typeId = filter.TypeId;
            var minPrice = filter.MinPrice;
            var maxPrice = filter.MaxPrice;
            var search = filter.Search?.Trim();

            return p =>
                (!brandId.HasValue || p.ProductBrandId == brandId.Value) &&

                (!typeId.HasValue || p.ProductTypeId == typeId.Value) &&

                (!minPrice.HasValue || p.Price >= minPrice.Value) &&

                (!maxPrice.HasValue || p.Price <= maxPrice.Value) &&

                (string.IsNullOrEmpty(search) || p.Name.Contains(search));
        }
    }
}
