using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypesController : ApiControllerBase
    {
        private readonly ITypeService _typeService;

        public TypesController(ITypeService typeService)
        {
            _typeService = typeService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllTypes(CancellationToken ct)
        {
            var types = await _typeService.GetAllTypesAsync(ct);

            return HandleResult(types);
        }
    }
}

