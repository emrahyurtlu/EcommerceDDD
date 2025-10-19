using ECommerce.Domain.Catalog;

namespace ECommerce.Application.Abstractions;

public interface IProductRepository
{
    Task<Product?> GetByIdForUpdateAsync(Guid id, CancellationToken ct); // tracked
    Task<bool> SkuExistsAsync(string sku, CancellationToken ct);
    Task AddAsync(Product p, CancellationToken ct);
    Task UpdateAsync(Product p, CancellationToken ct);
}