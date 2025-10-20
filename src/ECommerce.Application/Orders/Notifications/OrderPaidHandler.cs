using ECommerce.Application.Abstractions;
using ECommerce.Domain.DomainEvents;
using MediatR;

namespace ECommerce.Application.Orders.Notifications;

public sealed class OrderPaidHandler : INotificationHandler<DomainEvents.OrderPaid>
{
    private readonly IOrderRepository _orders;

    public OrderPaidHandler(IOrderRepository orders)
    {
        _orders = orders;
    }

    public async Task Handle(DomainEvents.OrderPaid notification, CancellationToken ct)
    {
        // Load order (read-only)
        var order = await _orders.GetByIdAsync(notification.OrderId, ct);
        if (order is null) return;

        // 1) Send receipt email
        var total = order.Total("USD").Amount; // or use order currency if you store it
        var subject = $"Your order {order.Id} is paid";
        var body = $@"
            <p>Hi,</p>
            <p>Thanks for your purchase. Your order <b>{order.Id}</b> is now <b>PAID</b>.</p>
            <p>Total: <b>${total:F2}</b></p>
            <p>We'll notify you when it ships.</p>";

        // await _email.SendAsync(order.Email.Value, subject, body, ct);

        // 2) Publish integration event (for other services/reporting)
        var payload = new
        {
            orderId = order.Id,
            customerId = order.CustomerId,
            total = total,
            status = order.Status.ToString(),
            paidAtUtc = DateTime.UtcNow
        };
        //await _bus.PublishAsync("orders.paid", payload, ct);
    }
}
