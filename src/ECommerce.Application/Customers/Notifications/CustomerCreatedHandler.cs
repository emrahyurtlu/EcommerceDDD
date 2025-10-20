using ECommerce.Application.Abstractions;
using ECommerce.Domain.DomainEvents;
using MediatR;

namespace ECommerce.Application.Customers.Notifications;

public sealed class CustomerCreatedHandler : INotificationHandler<DomainEvents.CustomerCreated>
{
    private readonly ICustomerRepository _customers;

    public CustomerCreatedHandler(ICustomerRepository customers)
    {
        _customers = customers;
    }

    public async Task Handle(DomainEvents.CustomerCreated notification, CancellationToken ct)
    {
        // Load the aggregate to access the email & name
        var customer = await _customers.GetByIdForUpdateAsync(notification.CustomerId, ct);
        if (customer is null) return;

        var subject = "Welcome to Our Store!";
        var body = $@"
            <p>Hi {customer.Name.First},</p>
            <p>Welcome aboard 🎉 — we’re thrilled to have you!</p>
            <p>Happy shopping,<br/>ECommerce Team</p>";

        //await _email.SendAsync(customer.Email.Value, subject, body, ct);
    }
}
