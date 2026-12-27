using E_Commerce.Application.DTOs.Users;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities.Users;
using E_Commerce.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly StoreDbContext _context;

        public AuthenticationService(
            UserManager<ApplicationUser> userManager,
            ITokenService tokenService,
            StoreDbContext context)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
        }

        public async Task<UserResponse> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);

            if (existingUser is not null)
                throw new InvalidOperationException("Email is already registered.");

            var user = new ApplicationUser
            {
                Email = request.Email,
                UserName = request.Email,
                DisplayName = request.DisplayName,
                PhoneNumber = request.PhoneNumber
            };

            var result = await _userManager.CreateAsync(
                user,
                request.Password
            );

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(e => e.Description)
                );

                throw new InvalidOperationException(errors);
            }

            var roles = await _userManager.GetRolesAsync(user);

            var token = _tokenService.CreateToken(
                user.Id,
                user.Email!,
                roles
            );

            return new UserResponse(
                user.Email!,
                user.DisplayName,
                token
            );
        }

        public async Task<UserResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
                throw new UnauthorizedAccessException("Invalid email or password.");

            var isPasswordValid = await _userManager.CheckPasswordAsync(
                user,
                request.Password
            );

            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Invalid email or password.");

            var roles = await _userManager.GetRolesAsync(user);

            var token = _tokenService.CreateToken(
                user.Id,
                user.Email!,
                roles
            );

            return new UserResponse(
                user.Email!,
                user.DisplayName,
                token
            );
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email) is not null;
        }

        public async Task<UserResponse> GetCurrentUserAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
                throw new KeyNotFoundException("User not found.");

            var roles = await _userManager.GetRolesAsync(user);

            var token = _tokenService.CreateToken(
                user.Id,
                user.Email!,
                roles
            );

            return new UserResponse(
                user.Email!,
                user.DisplayName,
                token
            );
        }
        public async Task<AddressDto?> GetAddressAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
                throw new KeyNotFoundException("User not found.");

            if (user.Address is null)
                return null;

            return new AddressDto(
                user.Address.FirstName,
                user.Address.LastName,
                user.Address.Street,
                user.Address.City,
                user.Address.Country
            );
        }
        public async Task<AddressDto> UpdateAddressAsync(
    string email,
    AddressDto addressDto)
        {
            var user = await _context.Users
                .Include(u => u.Address)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user is null)
                throw new KeyNotFoundException("User not found.");

            if (user.Address is null)
            {
                user.Address = new Address();
            }

            user.Address.FirstName = addressDto.FirstName;
            user.Address.LastName = addressDto.LastName;
            user.Address.Street = addressDto.Street;
            user.Address.City = addressDto.City;
            user.Address.Country = addressDto.Country;

            await _context.SaveChangesAsync();

            return new AddressDto(
                user.Address.FirstName,
                user.Address.LastName,
                user.Address.Street,
                user.Address.City,
                user.Address.Country
            );
        }
    }
}
