using Bai3.Models;
using Microsoft.EntityFrameworkCore;

namespace Bai3.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Price = 15000000 },
            new Product { Id = 2, Name = "Mouse", Price = 250000 },
            new Product { Id = 3, Name = "Keyboard", Price = 800000 },
            new Product { Id = 4, Name = "Monitor", Price = 5000000 },
            new Product { Id = 5, Name = "Headphone", Price = 1200000 }
        );
    }
}
