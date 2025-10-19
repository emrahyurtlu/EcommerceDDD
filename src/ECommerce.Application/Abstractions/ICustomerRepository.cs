using ECommerce.Domain.Customers;

namespace ECommerce.Application.Abstractions;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdForUpdateAsync(Guid id, CancellationToken ct); // tracked for mutation
    Task<Customer?> FindByEmailAsync(string email, CancellationToken ct);
    Task AddAsync(Customer customer, CancellationToken ct);
    Task UpdateAsync(Customer customer, CancellationToken ct);
}