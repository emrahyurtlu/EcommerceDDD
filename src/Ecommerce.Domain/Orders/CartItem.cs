using Ecommerce.Domain.Abstractions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Orders;

public sealed class CartItem : Entity<Guid>
{
    private CartItem() { } // EF
    public CartItem(Guid productId, Money unitPrice, Quantity quantity)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public Guid ProductId { get; private set; }
    public Money UnitPrice { get; private set; }
    public Quantity Quantity { get; private set; }

    public void Increase(Quantity q) => Quantity = new(Quantity.Value + q.Value);
    public void ChangeUnitPrice(Money price) => UnitPrice = price;
}
