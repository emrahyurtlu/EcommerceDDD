using ECommerce.Domain.Orders;

namespace ECommerce.Application.Abstractions;

public interface IOrderRepository
{
    Task<Order?> GetByIdForUpdateAsync(Guid id, CancellationToken ct);
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct); // AsNoTracking read
    Task AddAsync(Order order, CancellationToken ct);
    Task UpdateAsync(Order order, CancellationToken ct);
}