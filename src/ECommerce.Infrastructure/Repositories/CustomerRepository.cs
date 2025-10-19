using ECommerce.Application.Abstractions;
using ECommerce.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _db;
    public CustomerRepository(AppDbContext db) => _db = db;

    public Task<Customer?> GetByIdForUpdateAsync(Guid id, CancellationToken ct)
        => _db.Set<Customer>().FirstOrDefaultAsync(x => x.Id == id, ct); // tracked

    public Task<Customer?> FindByEmailAsync(string email, CancellationToken ct)
        => _db.Set<Customer>().AsNoTracking().FirstOrDefaultAsync(x => x.Email.Value == email, ct);

    public Task AddAsync(Customer c, CancellationToken ct)
        => _db.Set<Customer>().AddAsync(c, ct).AsTask();

    public Task UpdateAsync(Customer c, CancellationToken ct)
    {
        _db.Set<Customer>().Update(c); // useful when entity came detached/no-tracking
        return Task.CompletedTask;
    }
}
