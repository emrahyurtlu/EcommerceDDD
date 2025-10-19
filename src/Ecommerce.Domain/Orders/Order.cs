// File: ECommerce.Domain/Orders/Order.cs
using ECommerce.Domain.Abstractions;
using ECommerce.Domain.ValueObjects;
using static ECommerce.Domain.DomainEvents.DomainEvents;

namespace ECommerce.Domain.Orders;

/// <summary>
/// Order aggregate root: enforces payment/shipping invariants.
/// </summary>
public sealed class Order : AggregateRoot<Guid>
{
    private readonly List<OrderLine> _lines = new();
    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();
    private Order() { } // EF

    public Order(Guid customerId, Address shippingAddress, Email email)
    {
        Id = Guid.NewGuid();
        CustomerId = customerId;
        ShippingAddress = shippingAddress;
        Email = email;
        Status = OrderStatus.Created;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid CustomerId { get; private set; }
    public Address ShippingAddress { get; private set; }
    public Email Email { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public void AddLine(Guid productId, Money unitPrice, Quantity qty)
        => _lines.Add(new OrderLine(productId, unitPrice, qty));

    public Money Total(string currency = "USD")
        => _lines.Aggregate(Money.Zero(currency), (a, l) => a.Add(l.UnitPrice.Multiply(l.Quantity.Value)));

    public void MarkPaid()
    {
        if (Status != OrderStatus.Created) throw new InvalidOperationException("Order is not payable");
        Status = OrderStatus.Paid;
        AddDomainEvent(new OrderPaid(Id, CustomerId));
    }

    public void MarkShipped()
    {
        if (Status != OrderStatus.Paid) throw new InvalidOperationException("Order is not shippable");
        Status = OrderStatus.Shipped;
        AddDomainEvent(new OrderShipped(Id));
    }

    public void ChangeShipping(Address address) => ShippingAddress = address;
    public void ChangeEmail(Email email) => Email = email;
}
