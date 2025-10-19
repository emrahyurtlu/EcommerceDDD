using ECommerce.Application.Abstractions;
using ECommerce.Domain.Orders;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.Carts;

public sealed class CartService : ICartService
{
    private readonly ICartRepository _carts;
    private readonly IUnitOfWork _uow;

    public CartService(ICartRepository carts, IUnitOfWork uow) { _carts = carts; _uow = uow; }

    public async Task<Guid> CreateIfNotExistsAsync(Guid customerId, CancellationToken ct)
    {
        var cart = await _carts.GetByCustomerIdForUpdateAsync(customerId, ct);
        if (cart is null)
        {
            cart = new Cart(customerId);
            await _carts.AddAsync(cart, ct);
            await _uow.SaveChangesAsync(ct);
        }
        return cart.Id;
    }

    public async Task AddItemAsync(Guid customerId, Guid productId, decimal unitPrice, string currency, int quantity, CancellationToken ct)
    {
        var cart = await _carts.GetByCustomerIdForUpdateAsync(customerId, ct) ?? new Cart(customerId);
        cart.AddItem(productId, new Money(unitPrice, currency), Quantity.Create(quantity));

        if (cart.Id == default) await _carts.AddAsync(cart, ct);
        else await _carts.UpdateAsync(cart, ct);

        await _uow.SaveChangesAsync(ct);
    }

    public async Task RemoveItemAsync(Guid customerId, Guid productId, CancellationToken ct)
    {
        var cart = await _carts.GetByCustomerIdForUpdateAsync(customerId, ct) ?? throw new InvalidOperationException("Cart not found");
        cart.RemoveItem(productId);
        await _carts.UpdateAsync(cart, ct);
        await _uow.SaveChangesAsync(ct);
    }
}