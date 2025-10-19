using ECommerce.Application.Abstractions;
using ECommerce.Domain.Catalog;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.Products;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private readonly IUnitOfWork _uow;

    public ProductService(IProductRepository repo, IUnitOfWork uow) { _repo = repo; _uow = uow; }

    public async Task<Guid> CreateAsync(string sku, string name, decimal price, string currency, Guid categoryId, CancellationToken ct)
    {
        if (await _repo.SkuExistsAsync(sku, ct)) throw new InvalidOperationException("SKU already exists");
        var p = new Product(new Sku(sku), new ProductName(name), new Money(price, currency), categoryId);
        await _repo.AddAsync(p, ct);
        await _uow.SaveChangesAsync(ct);
        return p.Id;
    }

    public async Task RenameAsync(Guid id, string name, CancellationToken ct)
    {
        var p = await _repo.GetByIdForUpdateAsync(id, ct) ?? throw new InvalidOperationException("Product not found");
        p.Rename(new ProductName(name));
        await _uow.SaveChangesAsync(ct);
    }

    public async Task RepriceAsync(Guid id, decimal price, string currency, CancellationToken ct)
    {
        var p = await _repo.GetByIdForUpdateAsync(id, ct) ?? throw new InvalidOperationException("Product not found");
        p.Reprice(new Money(price, currency));
        await _uow.SaveChangesAsync(ct);
    }

    public async Task UpdateSkuAsync(Guid id, string sku, CancellationToken ct)
    {
        var p = await _repo.GetByIdForUpdateAsync(id, ct) ?? throw new InvalidOperationException("Product not found");
        p.UpdateSku(new Sku(sku));
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct)
    {
        var p = await _repo.GetByIdForUpdateAsync(id, ct) ?? throw new InvalidOperationException("Product not found");
        p.Deactivate();
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ReactivateAsync(Guid id, CancellationToken ct)
    {
        var p = await _repo.GetByIdForUpdateAsync(id, ct) ?? throw new InvalidOperationException("Product not found");
        p.Reactivate();
        await _uow.SaveChangesAsync(ct);
    }
}
