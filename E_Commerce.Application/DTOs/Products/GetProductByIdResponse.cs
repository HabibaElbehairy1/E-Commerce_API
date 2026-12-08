namespace E_Commerce.Application.DTOs.Products
{

    public record GetProductByIdResponse(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        string PictureUrl,
        string ProductType,
        string ProductBrand
    );
}