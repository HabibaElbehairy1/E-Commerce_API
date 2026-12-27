using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Orders
{
    public record OrderItemDto(
        int ProductId,
        string ProductName,
        string PictureUrl,
        decimal Price,
        int Quantity
    );
}
