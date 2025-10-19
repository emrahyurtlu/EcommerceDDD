using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.Orders;

public interface IOrderService
{
    Task<Guid> CheckoutAsync(Guid customerId, Address shipping, string email, IEnumerable<(Guid productId, decimal price, string currency, int qty)> lines, CancellationToken ct);
    Task MarkPaidAsync(Guid orderId, CancellationToken ct);
    Task MarkShippedAsync(Guid orderId, CancellationToken ct);
}
