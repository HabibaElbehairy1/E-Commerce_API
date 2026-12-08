using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork , IMapper mapper)
        {
           _unitOfWork = unitOfWork;
           _mapper = mapper;
        }

        public async Task<IReadOnlyList<GetAllProductsResponse>> GetAllProductsAsync(CancellationToken ct = default)
        {
            var repository = _unitOfWork.GetRepository<Product>();
            var products = await repository.GetAllAsync(ct);
            var result = _mapper.Map<IReadOnlyList<GetAllProductsResponse>>(products);
            return result;
        }

        public async Task<GetProductByIdResponse?> GetProductByIdAsync(Guid id, CancellationToken ct = default)
        {
            var repository = _unitOfWork.GetRepository<Product>();
            var product = await repository.GetByIdAsync(id,ct);
            var result = _mapper.Map<GetProductByIdResponse>(product);
            return result;
        }

        public Task<bool> CreateProductAsync(CreateProductRequest request, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }


        public Task<bool> UpdateProductAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
        public Task<bool> DeleteProductAsync(Guid id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

    }
}
