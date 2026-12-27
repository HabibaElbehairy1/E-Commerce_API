using E_Commerce.Application.DTOs.Users;
using E_Commerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(
            IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("Register")]
        public async Task<ActionResult<UserResponse>> Register(
            RegisterRequest request)
        {
            var result = await _authenticationService.RegisterAsync(request);

            return Ok(result);
        }

        [HttpPost("Login")]
        public async Task<ActionResult<UserResponse>> Login(
            LoginRequest request)
        {
            var result = await _authenticationService.LoginAsync(request);

            return Ok(result);
        }

        [HttpGet("EmailExists")]
        public async Task<ActionResult<bool>> EmailExists(
            [FromQuery] string email)
        {
            var result = await _authenticationService.EmailExistsAsync(email);

            return Ok(result);
        }

        [Authorize]
        [HttpGet("CurrentUser")]
        public async Task<ActionResult<UserResponse>> CurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (email is null)
                return Unauthorized();

            var result = await _authenticationService.GetCurrentUserAsync(email);

            return Ok(result);
        }

        [Authorize]
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDto>> GetAddress()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (email is null)
                return Unauthorized();

            var result = await _authenticationService.GetAddressAsync(email);

            return Ok(result);
        }

        [Authorize]
        [HttpPut("Address")]
        public async Task<ActionResult<AddressDto>> UpdateAddress(
            AddressDto addressDto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (email is null)
                return Unauthorized();

            var result = await _authenticationService.UpdateAddressAsync(
                email,
                addressDto
            );

            return Ok(result);
        }
    }
}
