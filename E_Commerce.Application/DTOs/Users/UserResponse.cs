using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Users
{
    public record UserResponse(
        string Email,
        string DisplayName,
        string Token);
}
