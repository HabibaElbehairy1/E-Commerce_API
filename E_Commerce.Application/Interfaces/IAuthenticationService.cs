using E_Commerce.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Interfaces
{
    public interface IAuthenticationService
    {
        Task<UserResponse> RegisterAsync(RegisterRequest request);

        Task<UserResponse> LoginAsync(LoginRequest request);

        Task<bool> EmailExistsAsync(string email);

        Task<UserResponse> GetCurrentUserAsync(string email);
        Task<AddressDto?> GetAddressAsync(string email);

        Task<AddressDto> UpdateAddressAsync(
            string email,
            AddressDto addressDto
        );
    }
}
