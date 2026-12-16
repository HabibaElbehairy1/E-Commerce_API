using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Specifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Interfaces
{
    public interface IProductService
    {
        Task<Result<IReadOnlyList<GetAllProductsResponse>>> GetAllProductsAsync(ProductFilterParams filter, CancellationToken ct = default);
        Task<Result<GetProductByIdResponse?>> GetProductByIdAsync(Guid id, CancellationToken ct = default);
        Task<Result> CreateProductAsync(CreateProductRequest request , Stream imageStream , string fileExtension , long fileLength , CancellationToken ct = default);
        Task<Result> UpdateProductAsync(Guid id,UpdateProductRequest request, CancellationToken ct = default);
        Task<Result> DeleteProductAsync(Guid id , CancellationToken ct = default);

    }
}
