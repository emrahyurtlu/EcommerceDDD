namespace ECommerce.Application.Carts;

public interface ICartService
{
    Task<Guid> CreateIfNotExistsAsync(Guid customerId, CancellationToken ct);
    Task AddItemAsync(Guid customerId, Guid productId, decimal unitPrice, string currency, int quantity, CancellationToken ct);
    Task RemoveItemAsync(Guid customerId, Guid productId, CancellationToken ct);
}
