using ECommerce.Application.Abstractions;
using ECommerce.Domain.Customers;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.Customers;

/// <summary>
/// Customer use cases. Controllers depend on services, services depend on repos+UoW.
/// </summary>
public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repo;
    private readonly IUnitOfWork _uow;

    public CustomerService(ICustomerRepository repo, IUnitOfWork uow)
    {
        _repo = repo; _uow = uow;
    }

    public async Task<Guid> CreateAsync(string first, string? middle, string last, string email, Address? defaultShip, CancellationToken ct)
    {
        if (await _repo.FindByEmailAsync(email, ct) is not null)
            throw new InvalidOperationException("Email already exists");

        var c = new Customer(Name.Create(first, middle, last), Email.Create(email), defaultShip);
        await _repo.AddAsync(c, ct);
        await _uow.SaveChangesAsync(ct);
        return c.Id;
    }

    public async Task UpdateNameAsync(Guid id, string first, string? middle, string last, CancellationToken ct)
    {
        var c = await _repo.GetByIdForUpdateAsync(id, ct) ?? throw new InvalidOperationException("Customer not found");
        c.UpdateName(Name.Create(first, middle, last)); // raises domain event
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ChangeEmailAsync(Guid id, string email, CancellationToken ct)
    {
        var c = await _repo.GetByIdForUpdateAsync(id, ct) ?? throw new InvalidOperationException("Customer not found");
        c.ChangeEmail(Email.Create(email)); // raises domain event
        await _uow.SaveChangesAsync(ct);
    }
}