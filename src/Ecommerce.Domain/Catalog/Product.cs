using ECommerce.Domain.Abstractions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Catalog;

/// <summary>
/// Product aggregate root.
/// </summary>
public sealed class Product : AggregateRoot<Guid>
{
    private Product() { } // EF

    public Product(Sku sku, ProductName name, Money price, Guid categoryId)
    {
        Id = Guid.NewGuid();
        Sku = sku;
        Name = name;
        Price = price;
        CategoryId = categoryId;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public Sku Sku { get; private set; }
    public ProductName Name { get; private set; }
    public Money Price { get; private set; }
    public Guid CategoryId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Behavior
    public void UpdateSku(Sku sku) => Sku = sku;
    public void Rename(ProductName name) => Name = name;
    public void Reprice(Money price) => Price = price;
    public void Deactivate() => IsActive = false;
    public void Reactivate() => IsActive = true;
}
