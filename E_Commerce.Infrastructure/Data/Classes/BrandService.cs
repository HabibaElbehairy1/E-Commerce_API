using E_Commerce.Application.DTOs.Brands;
using E_Commerce.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Data.Classes

{
    public class BrandService : IBrandService
    {
        public Task<IReadOnlyList<GetAllBrandsResponse>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
