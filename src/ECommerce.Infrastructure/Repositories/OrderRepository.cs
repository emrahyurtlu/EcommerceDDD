using ECommerce.Application.Abstractions;
using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;
    public OrderRepository(AppDbContext db) => _db = db;

    public Task<Order?> GetByIdForUpdateAsync(Guid id, CancellationToken ct)
        => _db.Set<Order>()
              .Include("_lines")
              .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct) =>
        _db.Set<Order>()
           .AsNoTracking()
           .Include(o => o.Lines)
           .FirstOrDefaultAsync(o => o.Id == id, ct);


    public Task AddAsync(Order order, CancellationToken ct)
        => _db.Set<Order>().AddAsync(order, ct).AsTask();

    public Task UpdateAsync(Order order, CancellationToken ct)
    {
        _db.Set<Order>().Update(order);
        return Task.CompletedTask;
    }
}
