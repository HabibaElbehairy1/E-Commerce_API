using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<ActionResult<OrderResponse>> CreateOrder(
            CreateOrderRequest request)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (email is null)
                return Unauthorized();

            var result = await _orderService.CreateOrderAsync(email, request);

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetOrders()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (email is null)
                return Unauthorized();

            var result = await _orderService.GetOrdersForUserAsync(email);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderResponse>> GetOrder(int id)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (email is null)
                return Unauthorized();

            var result = await _orderService.GetOrderByIdAsync(id, email);

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>>
            GetDeliveryMethods()
        {
            var result = await _orderService.GetDeliveryMethodsAsync();

            return Ok(result);
        }
    }
}