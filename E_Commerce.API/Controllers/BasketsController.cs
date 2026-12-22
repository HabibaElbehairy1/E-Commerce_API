using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketsController : ControllerBase
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBasket(
            [FromQuery] string id)
        {
            var basket = await _basketService.GetBasketAsync(id);

            if (basket is null)
                return NotFound();

            return Ok(basket);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrUpdateBasket(
            [FromBody] CustomerBasket basket)
        {
            var result =
                await _basketService.CreateOrUpdateBasketAsync(basket);

            if (result is null)
                return StatusCode(StatusCodes.Status500InternalServerError);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBasket(string id)
        {
            var deleted = await _basketService.DeleteBasketAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
