using Ecommerce.Domain.Abstractions;
using ECommerce.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ECommerce.Infrastructure;

/// <summary>
/// EF Core DbContext that also acts as UnitOfWork and publishes Domain Events after successful persist.
/// </summary>
public sealed class AppDbContext : DbContext, IUnitOfWork
{
    private readonly IMediator _mediator;

    public AppDbContext(DbContextOptions<AppDbContext> options, IMediator mediator) : base(options)
        => _mediator = mediator;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all IEntityTypeConfiguration<T> from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        // Collect domain events
        var domainEntities = ChangeTracker.Entries<Entity<Guid>>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var events = domainEntities.SelectMany(e => e.DomainEvents).ToList();

        // Persist first
        var result = await base.SaveChangesAsync(ct);

        // Then publish
        foreach (var ev in events)
            await _mediator.Publish(ev, ct);

        // Clear events
        domainEntities.ForEach(e => e.ClearDomainEvents());

        return result;
    }
}

