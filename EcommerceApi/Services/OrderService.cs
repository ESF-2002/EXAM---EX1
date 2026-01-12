using EcommerceApi.Models;

namespace EcommerceApi.Services;

public class OrderService : IOrderService
{
    private readonly IProductService _productService;
    private readonly Dictionary<string, decimal> _promoCodes = new()
    {
        { "DISCOUNT20", 0.20m },
        { "DISCOUNT10", 0.10m }
    };

    public OrderService(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<OrderResult> CreateOrder(OrderRequest request)
    {
        var errors = new List<string>();
        var orderProducts = new List<OrderProductResponse>();
        var discounts = new List<DiscountResponse>();

        decimal preDiscountSubtotal = 0m; // somme avant remise produit

        // Validation des produits
        foreach (var productRequest in request.Products)
        {
            var product = _productService.GetProductById(productRequest.Id);

            if (product == null)
            {
                errors.Add($"Le produit avec l'identifiant {productRequest.Id} n'existe pas");
                continue;
            }

            if (productRequest.Quantity > product.Stock)
            {
                errors.Add($"Il n'y a que {product.Stock} exemplaires pour le produit {product.Name}");
                continue;
            }

            decimal lineBase = product.Price * productRequest.Quantity; // before product discount
            preDiscountSubtotal += lineBase;

            decimal lineTotal = lineBase;
            if (productRequest.Quantity > 5)
            {
                lineTotal = lineTotal * 0.90m; // 10% de réduction sur le total du produit
            }

            orderProducts.Add(new OrderProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Quantity = productRequest.Quantity,
                PricePerUnit = product.Price, // Prix unitaire sans remise
                Total = Math.Round(lineTotal, 2)
            });
        }

        // Si des erreurs existent, retourner sans créer la commande
        if (errors.Count > 0)
        {
            return new OrderResult
            {
                IsSuccess = false,
                Errors = errors
            };
        }

        // Calcul du total après remises produit
        decimal subtotal = orderProducts.Sum(p => p.Total);

        // Validation du code promo - utiliser le montant avant remise produit pour la règle de seuil
        decimal promoDiscountPercentage = 0m;
        if (!string.IsNullOrEmpty(request.PromoCode))
        {
            var code = request.PromoCode.Trim().ToUpperInvariant();

            if (!_promoCodes.ContainsKey(code))
            {
                errors.Add("Le code promo est invalide");
            }
            else if (preDiscountSubtotal < 50m)
            {
                errors.Add("Les codes promo ne sont valables qu'à partir de 50 euros d'achat");
            }
            else
            {
                // récupérer pourcentage en décimal (0.20m pour 20%)
                promoDiscountPercentage = _promoCodes[code];
            }
        }

        // Si erreur de code promo, retourner
        if (errors.Count > 0)
        {
            return new OrderResult
            {
                IsSuccess = false,
                Errors = errors
            };
        }

        // Application des remises - calculer montants absolus
        decimal orderDiscountAmount = 0m;
        decimal promoDiscountAmount = 0m;

        // Remise automatique de 5% si total >= 100€ (sur subtotal après remises produit)
        if (subtotal >= 100m)
        {
            orderDiscountAmount = Math.Round(subtotal * 0.05m, 2);
            discounts.Add(new DiscountResponse
            {
                Type = "order",
                Value = orderDiscountAmount
            });
        }

        // Ajout de la remise promo si applicable
        if (promoDiscountPercentage > 0m)
        {
            promoDiscountAmount = Math.Round(subtotal * promoDiscountPercentage, 2);
            discounts.Add(new DiscountResponse
            {
                Type = "promo",
                Value = promoDiscountAmount
            });
        }

        // Calcul du total final (remises additives)
        var finalTotal = subtotal - orderDiscountAmount - promoDiscountAmount;

        // Mise à jour des stocks
        foreach (var productRequest in request.Products)
        {
            _productService.UpdateStock(productRequest.Id, productRequest.Quantity);
        }

        return new OrderResult
        {
            IsSuccess = true,
            OrderResponse = new OrderResponse
            {
                Products = orderProducts,
                Discounts = discounts,
                Total = Math.Round(finalTotal, 2)
            }
        };
    }
}
