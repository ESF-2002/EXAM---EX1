using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Data;

public class EcommerceDbContext : DbContext
{
    public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Promo> Promos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().HasKey(p => p.Id);
        modelBuilder.Entity<Promo>().HasKey(p => p.Id);

        // Seed data
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Produit A", Price = 10m, Stock = 20 },
            new Product { Id = 2, Name = "Produit B", Price = 15m, Stock = 30 },
            new Product { Id = 3, Name = "Produit C", Price = 25m, Stock = 10 },
            new Product { Id = 4, Name = "Produit D", Price = 50m, Stock = 5 },
            new Product { Id = 5, Name = "Produit E", Price = 100m, Stock = 15 }
        );

        modelBuilder.Entity<Promo>().HasData(
            new Promo { Id = 1, Code = "DISCOUNT10", Percentage = 0.10m },
            new Promo { Id = 2, Code = "DISCOUNT20", Percentage = 0.20m }
        );
    }
}

