using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Interfaces;
using E_Commerce.Application.Specifications;
using E_Commerce.Application.Specifications.Products;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork , IMapper mapper, IImageService imageService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _imageService = imageService;
        }

        public async Task<Result<IReadOnlyList<GetAllProductsResponse>>> GetAllProductsAsync(ProductFilterParams filter, CancellationToken ct = default)
        {
            var repository = _unitOfWork.GetRepository<Product>();
            var specification = new ProductsFilterSpecification(filter);
            var products = await repository.GetAllWithSpecAsync(specification,ct);
            var result = _mapper.Map<IReadOnlyList<GetAllProductsResponse>>(products);
            return Result.Success(result); 
        }

        public async Task<Result<GetProductByIdResponse?>> GetProductByIdAsync(Guid id, CancellationToken ct = default)
        {
            var repository = _unitOfWork.GetRepository<Product>();
            var specification = new ProductWithDetailsSpecification(id);
            var product = await repository.GetByIdWithSpecAsync(specification ,ct);
            if (product is null)
                return null;
            var result = _mapper.Map<GetProductByIdResponse>(product);
            return Result.Success(result);
        }

        public async Task<Result> CreateProductAsync(CreateProductRequest request, Stream imageStream, string fileExtension, long fileLength, CancellationToken ct = default)
        {
            var imageUrl = await _imageService.SaveImageAsync( imageStream , fileExtension , fileLength , ct);

            try
            {
                var product = Product.Create(
                    Guid.NewGuid(),
                    request.Name,
                    request.Description,
                    imageUrl,
                    request.Price,
                    request.BrandId,
                    request.TypeId
                );

                var repository = _unitOfWork.GetRepository<Product>();

                repository.Add(product);

                await _unitOfWork.SaveChangesAsync(ct);

                var specification = new ProductWithDetailsSpecification(product.Id);

                var createdProduct = await repository.GetByIdWithSpecAsync(specification,ct);

                if (createdProduct is null)
                {
                    throw new InvalidOperationException(
                        "Created product could not be retrieved."
                    );
                }

                var response = _mapper.Map<GetProductByIdResponse>(createdProduct);

                return Result.Success(response);

            }
            catch
            {
                await _imageService.DeleteImageAsync(
                    imageUrl,
                    CancellationToken.None);

                throw;
            }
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
