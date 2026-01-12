using EcommerceApi.Models;

namespace EcommerceApi.Services;

public interface IProductService
{
    List<ProductDto> GetAllProducts();
    Product? GetProductById(int id);
    bool UpdateStock(int productId, int quantity);
}
