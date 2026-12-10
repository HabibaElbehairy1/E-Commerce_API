using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.DTOs.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Interfaces
{
    public interface ITypeService
    {
        Task<Result<IReadOnlyList<GetAllTypesResponse>>> GetAllTypesAsync(CancellationToken ct = default);
    }
}
