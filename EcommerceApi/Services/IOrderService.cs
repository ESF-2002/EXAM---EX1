using EcommerceApi.Models;

namespace EcommerceApi.Services;

public interface IOrderService
{
    Task<OrderResult> CreateOrder(OrderRequest request);
}
