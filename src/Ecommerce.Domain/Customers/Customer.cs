// File: ECommerce.Domain/Customers/Customer.cs
using ECommerce.Domain.Abstractions;
using ECommerce.Domain.ValueObjects;
using static ECommerce.Domain.DomainEvents.DomainEvents;

namespace ECommerce.Domain.Customers;

/// <summary>
/// Customer aggregate root. Encapsulates person identity and default shipping info.
/// </summary>
public sealed class Customer : AggregateRoot<Guid>
{
    private Customer() { } // EF

    public Customer(Name name, Email email, Address? defaultShipping = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        DefaultShippingAddress = defaultShipping;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        AddDomainEvent(new CustomerCreated(Id));
    }

    public Name Name { get; private set; }
    public Email Email { get; private set; }
    public Address? DefaultShippingAddress { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Behavior methods (mutations through methods, not public setters)
    public void UpdateName(Name newName)
    {
        if (!IsActive) throw new InvalidOperationException("Inactive customer");
        if (newName == Name) return;
        Name = newName;
        AddDomainEvent(new CustomerNameUpdated(Id, newName.First, newName.Middle, newName.Last));
    }

    public void ChangeEmail(Email newEmail)
    {
        if (!IsActive) throw new InvalidOperationException("Inactive customer");
        if (newEmail == Email) return;
        Email = newEmail;
        AddDomainEvent(new CustomerEmailChanged(Id, newEmail.Value));
    }

    public void UpdateDefaultShipping(Address? address)
    {
        if (!IsActive) throw new InvalidOperationException("Inactive customer");
        DefaultShippingAddress = address;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
