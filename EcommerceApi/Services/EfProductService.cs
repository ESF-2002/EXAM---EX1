using EcommerceApi.Data;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Services;

public class EfProductService : IProductService
{
    private readonly EcommerceDbContext _db;
    private readonly object _lock = new();

    public EfProductService(EcommerceDbContext db)
    {
        _db = db;
        // Ensure database created and seeded
        _db.Database.EnsureCreated();
    }

    public List<ProductDto> GetAllProducts()
    {
        // Read-only projection
        return _db.Products.AsNoTracking()
            .Select(p => new ProductDto { Id = p.Id, Name = p.Name, Price = p.Price, Stock = p.Stock })
            .ToList();
    }

    public Product? GetProductById(int id)
    {
        return _db.Products.Find(id);
    }

    public bool UpdateStock(int productId, int quantity)
    {
        lock (_lock)
        {
            var p = _db.Products.Find(productId);
            if (p == null) return false;
            p.Stock -= quantity;
            _db.SaveChanges();
            return true;
        }
    }

    public bool TryReserveStock(int productId, int quantity)
    {
        lock (_lock)
        {
            var p = _db.Products.Find(productId);
            if (p == null) return false;
            if (p.Stock < quantity) return false;
            p.Stock -= quantity;
            _db.SaveChanges();
            return true;
        }
    }

    public void ReleaseStock(int productId, int quantity)
    {
        lock (_lock)
        {
            var p = _db.Products.Find(productId);
            if (p == null) return;
            p.Stock += quantity;
            _db.SaveChanges();
        }
    }

    public Promo? GetPromoByCode(string code)
    {
        return _db.Promos.AsNoTracking().FirstOrDefault(p => p.Code == code.ToUpperInvariant());
    }
}

