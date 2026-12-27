using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Payments
{
    public record PaymentIntentResponse(
        string ClientSecret,
        string PaymentIntentId
    );
}
