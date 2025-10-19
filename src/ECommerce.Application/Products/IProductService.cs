// File: ECommerce.Application/Products/IProductService.cs
namespace ECommerce.Application.Products;

public interface IProductService
{
    Task<Guid> CreateAsync(string sku, string name, decimal price, string currency, Guid categoryId, CancellationToken ct);
    Task RenameAsync(Guid productId, string name, CancellationToken ct);
    Task RepriceAsync(Guid productId, decimal price, string currency, CancellationToken ct);
    Task UpdateSkuAsync(Guid productId, string sku, CancellationToken ct);
    Task DeactivateAsync(Guid productId, CancellationToken ct);
    Task ReactivateAsync(Guid productId, CancellationToken ct);
}
