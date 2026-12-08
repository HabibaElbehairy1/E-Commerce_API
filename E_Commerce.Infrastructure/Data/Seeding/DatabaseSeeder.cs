using E_Commerce.Infrastructure.Data;


namespace E_Commerce.Infrastructure.Data.Seeding;

public class DatabaseSeeder(StoreDbContext dbContext, IEnumerable<IDataSeeder> seeders)
{
    public async Task SeedAll(CancellationToken ct = default)
    {
        foreach (var seeder in seeders.OrderBy(s => s.Order))
        {
            await seeder.SeedAsync(ct);
            await dbContext.SaveChangesAsync(ct);
        }
    }
}
