using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ApiControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllProducts(CancellationToken ct)
        {
            var products = await _productService.GetAllProductsAsync(ct);

            return HandleResult(products);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProduct(Guid id, CancellationToken ct)
        {
            var product = await _productService.GetProductByIdAsync(id, ct);

            return HandleResult(product);
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductRequest request, CancellationToken ct) 
        {
            var product = await _productService.CreateProductAsync(request, ct);
            return HandleResult(product);

        }
        [HttpPut]
        public async Task<IActionResult> UpdateProduct(Guid id, UpdateProductRequest request, CancellationToken ct)
        {
            var product = await _productService.UpdateProductAsync(id, request, ct);
            return HandleResult(product);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken ct)
        {
            var product = await _productService.DeleteProductAsync(id, ct);
            return HandleResult(product);
        }
    }
}
