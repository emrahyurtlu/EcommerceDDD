using ECommerce.Domain.Abstractions;
using ECommerce.Domain.ValueObjects;
using static ECommerce.Domain.DomainEvents.DomainEvents;

namespace ECommerce.Domain.Orders;

/// <summary>
/// Cart aggregate root: controls its CartItem children.
/// </summary>
public sealed class Cart : AggregateRoot<Guid>
{
    private readonly List<CartItem> _items = new();
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    private Cart() { } // EF

    public Cart(Guid customerId)
    {
        Id = Guid.NewGuid();
        CustomerId = customerId;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid CustomerId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public void AddItem(Guid productId, Money unitPrice, Quantity quantity)
    {
        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null)
            _items.Add(new CartItem(productId, unitPrice, quantity));
        else
            existing.Increase(quantity);

        AddDomainEvent(new CartItemAdded(Id, productId, quantity.Value));
    }

    public void RemoveItem(Guid productId)
    {
        var it = _items.FirstOrDefault(i => i.ProductId == productId);
        if (it is null) return;
        _items.Remove(it);
        AddDomainEvent(new CartItemRemoved(Id, productId));
    }

    public Money Total(string currency = "USD")
        => _items.Aggregate(Money.Zero(currency), (acc, l) => acc.Add(l.UnitPrice.Multiply(l.Quantity.Value)));
}