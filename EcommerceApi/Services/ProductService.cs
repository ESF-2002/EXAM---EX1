using EcommerceApi.Models;

namespace EcommerceApi.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products;
    private readonly object _lock = new();

    public ProductService()
    {
        _products = new List<Product>
        {
            new Product { Id = 1, Name = "Produit A", Price = 10m, Stock = 20 },
            new Product { Id = 2, Name = "Produit B", Price = 15m, Stock = 30 },
            new Product { Id = 3, Name = "Produit C", Price = 25m, Stock = 10 },
            new Product { Id = 4, Name = "Produit D", Price = 50m, Stock = 5 },
            new Product { Id = 5, Name = "Produit E", Price = 100m, Stock = 15 }
        };
    }

    public List<ProductDto> GetAllProducts()
    {
        lock (_lock)
        {
            return _products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            }).ToList();
        }
    }

    public Product? GetProductById(int id)
    {
        lock (_lock)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }

    public bool UpdateStock(int productId, int quantity)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return false;
            
            product.Stock -= quantity;
            return true;
        }
    }

    public bool TryReserveStock(int productId, int quantity)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return false;
            if (product.Stock < quantity) return false;
            product.Stock -= quantity;
            return true;
        }
    }

    public void ReleaseStock(int productId, int quantity)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return;
            product.Stock += quantity;
        }
    }

    public Promo? GetPromoByCode(string code)
    {
        return null;
    }
}
