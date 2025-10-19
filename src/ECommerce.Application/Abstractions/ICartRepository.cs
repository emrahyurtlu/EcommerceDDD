using ECommerce.Domain.Orders;

namespace ECommerce.Application.Abstractions;

public interface ICartRepository
{
    Task<Cart?> GetByCustomerIdForUpdateAsync(Guid customerId, CancellationToken ct);
    Task AddAsync(Cart cart, CancellationToken ct);
    Task UpdateAsync(Cart cart, CancellationToken ct);
}