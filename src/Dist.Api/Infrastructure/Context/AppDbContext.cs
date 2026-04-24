using Dist.Api.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace Dist.Api.Infrastructure.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<ProductPrice> Prices => Set<ProductPrice>();
    public DbSet<PriceTable> PriceTables => Set<PriceTable>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductPrice>().Property(p => p.Value).HasPrecision(18, 2);

        // Mapeamentos básicos para o In-Memory funcionar bem com tipos privados
        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<Customer>().HasKey(c => c.Id);
        modelBuilder.Entity<Product>().HasKey(p => p.Id);
    }
}
