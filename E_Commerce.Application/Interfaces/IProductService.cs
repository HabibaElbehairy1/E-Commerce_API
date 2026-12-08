using E_Commerce.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Interfaces
{
    public interface IProductService
    {
        Task<IReadOnlyList<GetAllProductsResponse>> GetAllProductsAsync(CancellationToken ct = default);
        Task<GetProductByIdResponse?> GetProductByIdAsync(Guid id, CancellationToken ct = default);
        Task<bool> CreateProductAsync(CreateProductRequest request, CancellationToken ct = default);
        Task<bool> UpdateProductAsync(Guid id,UpdateProductRequest request, CancellationToken ct = default);
        Task<bool> DeleteProductAsync(Guid id , CancellationToken ct = default);

    }
}
