using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Products
{
    public sealed record CreateProductRequest(
    string Name,
    string Description,
    decimal Price,
    Guid BrandId,
    Guid TypeId);
}
