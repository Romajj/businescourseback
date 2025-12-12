using businessKyrsBack.Database.Extensions;
using Microsoft.EntityFrameworkCore;

public static class SeedExtensions
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        var seeders = new List<IEntitySeeder>
        {
            new EmailTranslationSeeder(),
        };

        foreach (var seeder in seeders)
        {
            seeder.Seed(modelBuilder);
        }
    }
}