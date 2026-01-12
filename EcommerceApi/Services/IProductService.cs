using EcommerceApi.Models;

namespace EcommerceApi.Services;

public interface IProductService
{
    List<ProductDto> GetAllProducts();
    Product? GetProductById(int id);
    bool UpdateStock(int productId, int quantity);

    // New methods for EF-backed implementation
    bool TryReserveStock(int productId, int quantity);
    void ReleaseStock(int productId, int quantity);

    // Promo support
    Promo? GetPromoByCode(string code);
}
