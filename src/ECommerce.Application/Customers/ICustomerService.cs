using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.Customers;

public interface ICustomerService
{
    Task<Guid> CreateAsync(string first, string? middle, string last, string email, Address? defaultShip, CancellationToken ct);
    Task UpdateNameAsync(Guid id, string first, string? middle, string last, CancellationToken ct);
    Task ChangeEmailAsync(Guid id, string email, CancellationToken ct);
}