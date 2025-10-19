using ECommerce.Application.Abstractions;
using ECommerce.Domain.Orders;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.Orders;

public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;
    private readonly IUnitOfWork _uow;

    public OrderService(IOrderRepository orders, IUnitOfWork uow) { _orders = orders; _uow = uow; }

    public async Task<Guid> CheckoutAsync(Guid customerId, Address shipping, string email,
        IEnumerable<(Guid productId, decimal price, string currency, int qty)> lines, CancellationToken ct)
    {
        var order = new Order(customerId, shipping, Email.Create(email));
        foreach (var l in lines)
            order.AddLine(l.productId, new Money(l.price, l.currency), Quantity.Create(l.qty));

        await _orders.AddAsync(order, ct);
        await _uow.SaveChangesAsync(ct);
        return order.Id;
    }

    public async Task MarkPaidAsync(Guid orderId, CancellationToken ct)
    {
        var order = await _orders.GetByIdForUpdateAsync(orderId, ct) ?? throw new InvalidOperationException("Order not found");
        order.MarkPaid();           // raises event
        await _uow.SaveChangesAsync(ct);
    }

    public async Task MarkShippedAsync(Guid orderId, CancellationToken ct)
    {
        var order = await _orders.GetByIdForUpdateAsync(orderId, ct) ?? throw new InvalidOperationException("Order not found");
        order.MarkShipped();        // raises event
        await _uow.SaveChangesAsync(ct);
    }
}
