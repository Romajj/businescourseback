using Microsoft.EntityFrameworkCore;

public interface IEntitySeeder
{
    void Seed(ModelBuilder modelBuilder);
}