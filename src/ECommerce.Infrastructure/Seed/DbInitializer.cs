using ECommerce.Domain.Catalog;
using ECommerce.Domain.Customers;
using ECommerce.Domain.Orders;
using ECommerce.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Seed;

/// <summary>
/// Applies migrations and seeds initial data if the database is empty.
/// Idempotent: if any key tables already contain data, no seeding is performed.
/// </summary>
public static class DbInitializer
{
    public static async Task MigrateAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        // If there are no migrations in the assembly, fall back to EnsureCreated for dev convenience.
        var allMigrations = await db.Database.GetPendingMigrationsAsync(ct);
        if (!allMigrations.Any())
        {
            logger.LogWarning("No migrations found. Calling EnsureCreated() for development bootstrap.");
            await db.Database.EnsureCreatedAsync(ct);
            return;
        }

        // Otherwise, migrate as usual.
        await db.Database.MigrateAsync(ct);
        logger.LogInformation("Database migration checked/applied successfully.");
    }

    public static async Task SeedAsync(AppDbContext db, ILogger logger, CancellationToken ct)
    {
        // Guard: if we already have data in essential tables, skip seeding
        var hasAnyData =
            await db.Set<Product>().AnyAsync(ct) ||
            await db.Set<Category>().AnyAsync(ct) ||
            await db.Set<Customer>().AnyAsync(ct) ||
            await db.Set<Order>().AnyAsync(ct);

        if (hasAnyData)
        {
            logger.LogInformation("Seed skipped: data already exists.");
            return;
        }

        logger.LogInformation("Seeding initial data...");

        // 1) Categories
        var catBooks = new Category("Books");
        var catElectronics = new Category("Electronics");
        var catClothing = new Category("Clothing");

        await db.Set<Category>().AddRangeAsync(new[] { catBooks, catElectronics, catClothing }, ct);
        await db.SaveChangesAsync(ct);

        // 2) Products (use created category ids)
        var pCleanArchBook = new Product(new Sku("BK-CA-001"), new ProductName("Clean Architecture"), new Money(39.90m, "USD"), catBooks.Id);
        var pDDDBook = new Product(new Sku("BK-DDD-001"), new ProductName("Domain-Driven Design"), new Money(49.90m, "USD"), catBooks.Id);
        var pHeadphones = new Product(new Sku("EL-HP-001"), new ProductName("Wireless Headphones"), new Money(129.00m, "USD"), catElectronics.Id);
        var pTShirt = new Product(new Sku("CL-TS-001"), new ProductName("Basic T-Shirt"), new Money(19.99m, "USD"), catClothing.Id);

        await db.Set<Product>().AddRangeAsync(new[] { pCleanArchBook, pDDDBook, pHeadphones, pTShirt }, ct);
        await db.SaveChangesAsync(ct);

        // 3) Customers
        var custAlice = new Customer(
            Name.Create("Alice", null, "Walker"),
            Email.Create("alice@example.com"),
            new Address("101 Main St", "Austin", "TX", "73301", "US")
        );

        var custBob = new Customer(
            Name.Create("Bob", "J.", "Stone"),
            Email.Create("bob@example.com"),
            new Address("202 Pine Ave", "Seattle", "WA", "98101", "US")
        );

        await db.Set<Customer>().AddRangeAsync(new[] { custAlice, custBob }, ct);
        await db.SaveChangesAsync(ct);

        // 4) A sample cart for Bob with items
        var cartBob = new Cart(custBob.Id);
        cartBob.AddItem(pTShirt.Id, new Money(19.99m, "USD"), Quantity.Create(2));
        cartBob.AddItem(pHeadphones.Id, new Money(129.00m, "USD"), Quantity.Create(1));
        await db.Set<Cart>().AddAsync(cartBob, ct);
        await db.SaveChangesAsync(ct);

        // 5) A sample order for Alice
        var orderAlice = new Order(
            custAlice.Id,
            new Address("101 Main St", "Austin", "TX", "73301", "US"),
            Email.Create("alice@example.com")
        );
        orderAlice.AddLine(pCleanArchBook.Id, new Money(39.90m, "USD"), Quantity.Create(1));
        orderAlice.AddLine(pDDDBook.Id, new Money(49.90m, "USD"), Quantity.Create(1));

        await db.Set<Order>().AddAsync(orderAlice, ct);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Seeding completed.");
    }
}
