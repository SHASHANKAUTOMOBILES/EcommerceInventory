
using Microsoft.EntityFrameworkCore;
using ECommerceInventory.Models;

namespace ECommerceInventory.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>()
            .HasOne<Product>()
            .WithMany()
            .HasForeignKey(o => o.ProductId);

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Price = 45000,
                Stock = 5,
                Version = 0
            },
            new Product
            {
                Id = 2,
                Name = "Mobile",
                Price = 15000,
                Stock = 10,
                Version = 0
            },
            new Product
            {
                Id = 3,
                Name = "Keyboard",
                Price = 800,
                Stock = 20,
                Version = 0
            }
        );
    }
}
