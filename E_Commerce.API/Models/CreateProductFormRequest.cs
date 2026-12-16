using System.ComponentModel.DataAnnotations;

namespace E_Commerce.API.Models
{
    public class CreateProductFormRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public IFormFile Picture { get; set; } = null!;

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        public Guid BrandId { get; set; }

        public Guid TypeId { get; set; }
    }
}
