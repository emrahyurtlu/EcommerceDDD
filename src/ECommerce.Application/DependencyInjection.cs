using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ECommerce.Application;

/// <summary>
/// Registers Application-layer services and MediatR handlers in this assembly.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));

        // Services
        services.AddScoped<Customers.ICustomerService, Customers.CustomerService>();
        services.AddScoped<Products.IProductService, Products.ProductService>();
        services.AddScoped<Carts.ICartService, Carts.CartService>();
        services.AddScoped<Orders.IOrderService, Orders.OrderService>();

        // Registers the notifications
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));

        return services;
    }
}