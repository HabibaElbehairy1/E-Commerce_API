using E_Commerce.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Payments
{
    public record CreatePaymentRequest(
        string BasketId,
        int DeliveryMethodId,
        AddressDto ShippingAddress
    );
}
