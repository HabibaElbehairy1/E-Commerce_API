using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data.Seeding.Data.Models;

namespace E_Commerce.Infrastructure.Data.Seeding;

public class ProductTypeSeeder(StoreDbContext dbContext) : IDataSeeder
{
    public int Order => 2;

    public async Task SeedAsync(CancellationToken ct = default)
        => await JsonSeeder.SeedIfEmpty<ProductType, ProductTypeSeedData>
            (dbContext.Types, "ProductTypes.json", r => ProductType.Create(r.Id, r.Name));
}
