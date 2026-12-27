using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Users
{
    public record RegisterRequest(
        string Email,
        string Password,
        string DisplayName,
        string PhoneNumber);
}