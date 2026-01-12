namespace EcommerceApi.Models;

public class Promo
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
}

