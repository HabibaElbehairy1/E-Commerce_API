
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data.Seeding.Data.Models;

namespace E_Commerce.Infrastructure.Data.Seeding;


public class ProductBrandSeeder(StoreDbContext dbContext) : IDataSeeder
{
    public int Order => 1;

    public async Task SeedAsync(CancellationToken ct = default)
        => await JsonSeeder.SeedIfEmpty<ProductBrand, ProductBrandSeedModel>
            (dbContext.Brands, "ProductBrands.json", r => ProductBrand.Create(r.Id, r.Name));
}
