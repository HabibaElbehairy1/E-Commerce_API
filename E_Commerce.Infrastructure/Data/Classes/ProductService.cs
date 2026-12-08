using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Data.Classes

{
    public class ProductService(StoreDbContext dbContext) : IProductService
    {
        public async Task<IReadOnlyList<GetAllProductsResponse>> GetAllProductsAsync(CancellationToken ct = default)
        {
            return await dbContext.Products
            .AsNoTracking()
            .ProjectToType<GetAllProductsResponse>()
            .ToListAsync(ct);
        }

        public async Task<GetProductByIdResponse> GetProductByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await dbContext.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .ProjectToType<GetProductByIdResponse>()
            .FirstOrDefaultAsync(ct);
        }
    }
}
