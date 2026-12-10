using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.DTOs.Types;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Services
{
    public class TypeService : ITypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TypeService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<GetAllTypesResponse>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var repository = _unitOfWork.GetRepository<ProductType>();
            var types = await repository.GetAllAsync(ct);
            var result = _mapper.Map<IReadOnlyList<GetAllTypesResponse>>(types);
            return Result.Success(result);
        }
    }
}
