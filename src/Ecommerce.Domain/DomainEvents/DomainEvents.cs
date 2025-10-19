// File: ECommerce.Domain/DomainEvents/DomainEvents.cs
using MediatR;

namespace ECommerce.Domain.DomainEvents;

/// <summary>
/// Domain event contracts (MediatR INotification).
/// </summary>
public static class DomainEvents
{
    // Customer
    public sealed record CustomerCreated(Guid CustomerId) : INotification;
    public sealed record CustomerNameUpdated(Guid CustomerId, string First, string? Middle, string Last) : INotification;
    public sealed record CustomerEmailChanged(Guid CustomerId, string Email) : INotification;

    // Cart
    public sealed record CartItemAdded(Guid CartId, Guid ProductId, int Quantity) : INotification;
    public sealed record CartItemRemoved(Guid CartId, Guid ProductId) : INotification;

    // Order
    public sealed record OrderPaid(Guid OrderId, Guid CustomerId) : INotification;
    public sealed record OrderShipped(Guid OrderId) : INotification;
}