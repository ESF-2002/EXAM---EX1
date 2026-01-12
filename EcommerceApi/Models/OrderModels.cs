namespace EcommerceApi.Models;

public class OrderRequest
{
    public List<OrderProductRequest> Products { get; set; } = new();
    public string? PromoCode { get; set; }
}

public class OrderProductRequest
{
    public int Id { get; set; }
    public int Quantity { get; set; }
}

public class OrderResponse
{
    public List<OrderProductResponse> Products { get; set; } = new();
    public List<DiscountResponse> Discounts { get; set; } = new();
    public decimal Total { get; set; }
}

public class OrderProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal PricePerUnit { get; set; }
    public decimal Total { get; set; }
}

public class DiscountResponse
{
    public string Type { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class OrderResult
{
    public bool IsSuccess { get; set; }
    public OrderResponse? OrderResponse { get; set; }
    public List<string> Errors { get; set; } = new();
}
