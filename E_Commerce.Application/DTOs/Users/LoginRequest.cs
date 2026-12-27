using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Users
{
    public record LoginRequest(
        string Email,
        string Password
    );
}
