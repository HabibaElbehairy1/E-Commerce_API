using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Brands;
using E_Commerce.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Interfaces
{
    public interface IBrandService
    {
        Task<Result<IReadOnlyList<GetAllBrandsResponse>>> GetAllBrandsAsync(CancellationToken ct = default);
    }
}
