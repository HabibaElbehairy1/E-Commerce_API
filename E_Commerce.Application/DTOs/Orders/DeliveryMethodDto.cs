using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Orders
{
    public record DeliveryMethodDto(
        int Id,
        string ShortName,
        string Description,
        string DeliveryTime,
        decimal Price
    );
}
