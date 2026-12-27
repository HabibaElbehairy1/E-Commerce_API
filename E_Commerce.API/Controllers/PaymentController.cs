using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.DTOs.Payments;
using E_Commerce.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<ActionResult<PaymentIntentResponse>> CreatePaymentIntent(
            CreatePaymentRequest request)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (email is null)
                return Unauthorized();

            var result = await _paymentService.CreateOrUpdatePaymentIntentAsync(
                request.BasketId,
                email,
                request.DeliveryMethodId,
                request.ShippingAddress);

            return Ok(result);
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            using var reader = new StreamReader(Request.Body);
            var payload = await reader.ReadToEndAsync();

            var signature = Request.Headers["Stripe-Signature"];

            var result = await _paymentService.HandlePaymentWebhookAsync(payload, signature);

            if (result is null)
                return BadRequest();

            return Ok(result);
        }
    }
}
