using ECommerce.Domain.Abstractions;

namespace ECommerce.Domain.Catalog;

/// <summary>
/// Category can be considered an aggregate root if it enforces own rules.
/// </summary>
public sealed class Category : AggregateRoot<Guid>
{
    private Category() { } // EF
    public Category(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
        IsActive = true;
    }

    public string Name { get; private set; }
    public bool IsActive { get; private set; }

    public void Rename(string name) => Name = name;
    public void Deactivate() => IsActive = false;
}
