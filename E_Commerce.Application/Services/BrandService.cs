using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Brands;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.DTOs.Types;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Services
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BrandService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<GetAllBrandsResponse>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var repository = _unitOfWork.GetRepository<ProductBrand>();
            var brands = await repository.GetAllAsync(ct);
            var result = _mapper.Map<IReadOnlyList<GetAllBrandsResponse>>(brands);
            return Result.Success(result);
        }
    }
}
