using Domain.Entities;
using Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Dealer> Dealers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CarConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BrandConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CityConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DealerConfiguration).Assembly);
    }
}