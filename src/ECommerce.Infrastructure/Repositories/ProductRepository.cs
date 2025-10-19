using ECommerce.Application.Abstractions;
using ECommerce.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;
    public ProductRepository(AppDbContext db) => _db = db;

    public Task<Product?> GetByIdForUpdateAsync(Guid id, CancellationToken ct)
        => _db.Set<Product>().FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> SkuExistsAsync(string sku, CancellationToken ct)
        => _db.Set<Product>().AnyAsync(x => x.Sku.Value == sku, ct);

    public Task AddAsync(Product p, CancellationToken ct)
        => _db.Set<Product>().AddAsync(p, ct).AsTask();

    public Task UpdateAsync(Product p, CancellationToken ct)
    {
        _db.Set<Product>().Update(p);
        return Task.CompletedTask;
    }
}
