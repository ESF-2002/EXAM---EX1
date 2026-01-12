using EcommerceApi.Models;
using EcommerceApi.Services;
using Xunit;

namespace EcommerceApi.Tests;

public class OrderServiceTests
{
    private IOrderService CreateOrderService()
    {
        var productService = new ProductService();
        return new OrderService(productService);
    }

    [Fact]
    public async Task CreateOrder_ValidOrder_ShouldSucceed()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 1, Quantity = 2 },
                new() { Id = 2, Quantity = 3 }
            }
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.OrderResponse);
        Assert.Equal(2, result.OrderResponse.Products.Count);
        Assert.Equal(65m, result.OrderResponse.Total); // (10*2) + (15*3) = 65
    }

    [Fact]
    public async Task CreateOrder_NonExistingProduct_ShouldFail()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 999, Quantity = 1 }
            }
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Le produit avec l'identifiant 999 n'existe pas", result.Errors);
    }

    [Fact]
    public async Task CreateOrder_InsufficientStock_ShouldFail()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 1, Quantity = 100 } // Stock = 20
            }
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Il n'y a que", result.Errors[0]);
        Assert.Contains("Produit A", result.Errors[0]);
    }

    [Fact]
    public async Task CreateOrder_QuantityGreaterThan5_ShouldApply10PercentDiscount()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 1, Quantity = 6 } // Prix = 10, quantité = 6, remise 10%
            }
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.True(result.IsSuccess);
        // Prix avec remise: 10 * 0.9 * 6 = 54
        Assert.Equal(54m, result.OrderResponse!.Total);
    }

    [Fact]
    public async Task CreateOrder_TotalOver100_ShouldApply5PercentOrderDiscount()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 5, Quantity = 2 } // Prix = 100 * 2 = 200
            }
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(result.OrderResponse!.Discounts);
        Assert.Equal("order", result.OrderResponse.Discounts[0].Type);
        Assert.Equal(10m, result.OrderResponse.Discounts[0].Value); // 200 * 0.05 = 10
        Assert.Equal(190m, result.OrderResponse.Total); // 200 - 10
    }

    [Fact]
    public async Task CreateOrder_ValidPromoCode_ShouldApplyDiscount()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 5, Quantity = 1 } // Prix = 100
            },
            PromoCode = "DISCOUNT20"
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.OrderResponse!.Discounts.Count);
        
        var orderDiscount = result.OrderResponse.Discounts.First(d => d.Type == "order");
        Assert.Equal(5m, orderDiscount.Value); // 100 * 0.05
        
        var promoDiscount = result.OrderResponse.Discounts.First(d => d.Type == "promo");
        Assert.Equal(20m, promoDiscount.Value); // 100 * 0.20
        
        // Total avec remises additives: 100 * (1 - 0.05 - 0.20) = 75
        Assert.Equal(75m, result.OrderResponse.Total);
    }

    [Fact]
    public async Task CreateOrder_InvalidPromoCode_ShouldFail()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 5, Quantity = 1 }
            },
            PromoCode = "INVALID"
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Le code promo est invalide", result.Errors);
    }

    [Fact]
    public async Task CreateOrder_PromoCodeUnder50Euros_ShouldFail()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 1, Quantity = 2 } // Prix = 10 * 2 = 20
            },
            PromoCode = "DISCOUNT10"
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Les codes promo ne sont valables qu'à partir de 50 euros d'achat", result.Errors);
    }

    [Fact]
    public async Task CreateOrder_MultipleErrors_ShouldReturnAllErrors()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 999, Quantity = 1 },
                new() { Id = 1, Quantity = 100 }
            }
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public async Task CreateOrder_AdditiveDiscounts_200EurosOrder()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 5, Quantity = 2 } // 100 * 2 = 200
            },
            PromoCode = "DISCOUNT10"
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.True(result.IsSuccess);
        // 200 * (1 - 0.05 - 0.10) = 200 * 0.85 = 170
        Assert.Equal(170m, result.OrderResponse!.Total);
    }

    [Fact]
    public async Task CreateOrder_ShouldUpdateStock()
    {
        // Arrange
        var productService = new ProductService();
        var service = new OrderService(productService);
        var initialStock = productService.GetProductById(1)!.Stock;
        
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 1, Quantity = 3 }
            }
        };

        // Act
        await service.CreateOrder(request);
        var newStock = productService.GetProductById(1)!.Stock;

        // Assert
        Assert.Equal(initialStock - 3, newStock);
    }

    [Fact]
    public async Task CreateOrder_FailedOrder_ShouldNotUpdateStock()
    {
        // Arrange
        var productService = new ProductService();
        var service = new OrderService(productService);
        var initialStock = productService.GetProductById(1)!.Stock;
        
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 999, Quantity = 1 }
            }
        };

        // Act
        await service.CreateOrder(request);
        var newStock = productService.GetProductById(1)!.Stock;

        // Assert
        Assert.Equal(initialStock, newStock);
    }

    [Fact]
    public async Task CreateOrder_Discount10Code_ShouldApply10Percent()
    {
        // Arrange
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<OrderProductRequest>
            {
                new() { Id = 5, Quantity = 1 } // Prix = 100
            },
            PromoCode = "DISCOUNT10"
        };

        // Act
        var result = await service.CreateOrder(request);

        // Assert
        Assert.True(result.IsSuccess);
        var promoDiscount = result.OrderResponse!.Discounts.First(d => d.Type == "promo");
        Assert.Equal(10m, promoDiscount.Value); // 100 * 0.10
        Assert.Equal(85m, result.OrderResponse.Total); // 100 * (1 - 0.05 - 0.10)
    }
}
