using E_Commerce.API.Models;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Interfaces;
using E_Commerce.Application.Specifications;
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
        public async Task<IActionResult> GetAllProducts([FromQuery] ProductFilterParams filter, CancellationToken ct)
        {
            var products = await _productService.GetAllProductsAsync(filter,ct);

            return HandleResult(products);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProduct(Guid id, CancellationToken ct)
        {
            var product = await _productService.GetProductByIdAsync(id, ct);

            return HandleResult(product);
        }


        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductFormRequest request , CancellationToken ct)
        {
            await using var imageStream = request.Picture.OpenReadStream();

            var productRequest = new CreateProductRequest(
                request.Name,
                request.Description,
                request.Price,
                request.BrandId,
                request.TypeId
            );

            var result = await _productService.CreateProductAsync(
                productRequest,
                imageStream,
                Path.GetExtension(request.Picture.FileName),
                request.Picture.Length,ct
            );

            return HandleResult(result);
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
