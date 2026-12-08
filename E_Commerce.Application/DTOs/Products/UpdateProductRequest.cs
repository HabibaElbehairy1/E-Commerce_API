using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Products
{
    public sealed record UpdateProductRequest(
    Guid Id,
    string Name,
    string Description,
    decimal Price);
}
