using AutoMapper;
using E_Commerce.Application.Common;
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

        public async Task<Result<IReadOnlyList<GetAllProductsResponse>>> GetAllProductsAsync(CancellationToken ct = default)
        {
            var repository = _unitOfWork.GetRepository<Product>();
            var products = await repository.GetAllAsync(ct);
            var result = _mapper.Map<IReadOnlyList<GetAllProductsResponse>>(products);
            return Result.Success(result); 
        }

        public async Task<Result<GetProductByIdResponse?>> GetProductByIdAsync(Guid id, CancellationToken ct = default)
        {
            var repository = _unitOfWork.GetRepository<Product>();
            var product = await repository.GetByIdAsync(id,ct);
            if (product is null)
                return null;
            var result = _mapper.Map<GetProductByIdResponse>(product);
            return Result.Success(result);;
        }

        public async Task<Result> CreateProductAsync(CreateProductRequest request, CancellationToken ct = default)
        {
            var product = Product.Create(
            Guid.NewGuid(),
            request.Name,
            request.Description,
            request.PictureUrl,
            request.Price,
            request.BrandId,
            request.TypeId
            );

           var repository = _unitOfWork.GetRepository<Product>();
           repository.Add(product);
           await _unitOfWork.SaveChangesAsync(ct);
           return Result.Success(); 
        }


        public async Task<Result> UpdateProductAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default)
        {
            var repository = _unitOfWork.GetRepository<Product>();

            var product = await repository.GetByIdAsync(id, ct);

            if (product is null)
               return Result.Failure(
                        Error.NotFound(
                            "Product.NotFound",
                            "Product was not found."
                        )
                    );

            product.Update(
                request.Name,
                request.Description,
                request.Price
            );

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }

        public async Task<Result> DeleteProductAsync(Guid id, CancellationToken ct = default)
        {

            var repository = _unitOfWork.GetRepository<Product>();

            var product = await repository.GetByIdAsync(id, ct);

            if (product is null)
                return Result.Failure(
                        Error.NotFound(
                            "Product.NotFound",
                            "Product was not found."
                        )
                    );
            repository.Delete(product);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();

        }
    }
}
