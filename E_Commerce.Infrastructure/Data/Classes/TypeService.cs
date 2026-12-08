using E_Commerce.Application.DTOs.Types;
using E_Commerce.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Data.Classes

{
    public class TypeService : ITypeService
    {
        public Task<IReadOnlyList<GetAllTypesResponse>> GetAllTypesAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
