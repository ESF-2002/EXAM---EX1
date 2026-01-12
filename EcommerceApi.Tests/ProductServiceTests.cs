using EcommerceApi.Services;
using Xunit;

namespace EcommerceApi.Tests;

public class ProductServiceTests
{
    [Fact]
    public void GetAllProducts_ShouldReturn5Products()
    {
        // Arrange
        var service = new ProductService();

        // Act
        var products = service.GetAllProducts();

        // Assert
        Assert.Equal(5, products.Count);
    }

    [Fact]
    public void GetAllProducts_ShouldReturnProductsWithCorrectFormat()
    {
        // Arrange
        var service = new ProductService();

        // Act
        var products = service.GetAllProducts();
        var firstProduct = products.First();

        // Assert
        Assert.True(firstProduct.Id > 0);
        Assert.NotEmpty(firstProduct.Name);
        Assert.True(firstProduct.Price > 0);
        Assert.True(firstProduct.Stock >= 0);
    }

    [Fact]
    public void GetProductById_ExistingProduct_ShouldReturnProduct()
    {
        // Arrange
        var service = new ProductService();

        // Act
        var product = service.GetProductById(1);

        // Assert
        Assert.NotNull(product);
        Assert.Equal("Produit A", product.Name);
        Assert.Equal(10m, product.Price);
    }

    [Fact]
    public void GetProductById_NonExistingProduct_ShouldReturnNull()
    {
        // Arrange
        var service = new ProductService();

        // Act
        var product = service.GetProductById(999);

        // Assert
        Assert.Null(product);
    }

    [Fact]
    public void UpdateStock_ValidProduct_ShouldDecreaseStock()
    {
        // Arrange
        var service = new ProductService();
        var initialStock = service.GetProductById(1)!.Stock;

        // Act
        var result = service.UpdateStock(1, 5);
        var newStock = service.GetProductById(1)!.Stock;

        // Assert
        Assert.True(result);
        Assert.Equal(initialStock - 5, newStock);
    }

    [Fact]
    public void UpdateStock_InvalidProduct_ShouldReturnFalse()
    {
        // Arrange
        var service = new ProductService();

        // Act
        var result = service.UpdateStock(999, 5);

        // Assert
        Assert.False(result);
    }
}
