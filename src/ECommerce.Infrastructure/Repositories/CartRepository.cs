using ECommerce.Application.Abstractions;
using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public sealed class CartRepository : ICartRepository
{
    private readonly AppDbContext _db;
    public CartRepository(AppDbContext db) => _db = db;

    public Task<Cart?> GetByCustomerIdForUpdateAsync(Guid customerId, CancellationToken ct)
        => _db.Set<Cart>()
              .Include("_items")                  // load child items for behavior
              .FirstOrDefaultAsync(x => x.CustomerId == customerId, ct);

    public Task AddAsync(Cart cart, CancellationToken ct)
        => _db.Set<Cart>().AddAsync(cart, ct).AsTask();

    public Task UpdateAsync(Cart cart, CancellationToken ct)
    {
        _db.Set<Cart>().Update(cart);
        return Task.CompletedTask;
    }
}
