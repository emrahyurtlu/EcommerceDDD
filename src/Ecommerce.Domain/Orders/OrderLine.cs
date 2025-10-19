// File: ECommerce.Domain/Orders/Order.cs
using Ecommerce.Domain.Abstractions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Orders;

public sealed class OrderLine : Entity<Guid>
{
    private OrderLine() { } // EF
    public OrderLine(Guid productId, Money unitPrice, Quantity quantity)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public Guid ProductId { get; private set; }
    public Money UnitPrice { get; private set; }
    public Quantity Quantity { get; private set; }

    public void ChangeQuantity(Quantity q) => Quantity = q;
    public void ChangeUnitPrice(Money price) => UnitPrice = price;
}
