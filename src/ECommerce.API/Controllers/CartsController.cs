using ECommerce.Application.Carts;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/carts")]
public sealed class CartsController : ControllerBase
{
    private readonly ICartService _service;
    public CartsController(ICartService service) => _service = service;

    [HttpPost("{customerId:guid}")]
    public async Task<IActionResult> CreateIfNotExists(Guid customerId, CancellationToken ct)
    {
        var id = await _service.CreateIfNotExistsAsync(customerId, ct);
        return CreatedAtAction(nameof(GetByCustomer), new { customerId }, new { id, customerId });
    }

    [HttpGet("{customerId:guid}")]
    public IActionResult GetByCustomer(Guid customerId) => Ok(new { customerId });

    [HttpPost("{customerId:guid}/items")]
    public async Task<IActionResult> AddItem(Guid customerId, [FromBody] AddItemDto dto, CancellationToken ct)
    {
        await _service.AddItemAsync(customerId, dto.ProductId, dto.UnitPrice, dto.Currency ?? "USD", dto.Quantity, ct);
        return NoContent();
    }

    [HttpDelete("{customerId:guid}/items/{productId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid customerId, Guid productId, CancellationToken ct)
    {
        await _service.RemoveItemAsync(customerId, productId, ct);
        return NoContent();
    }
}

public sealed class AddItemDto
{
    public Guid ProductId { get; init; }
    public decimal UnitPrice { get; init; }
    public string? Currency { get; init; }
    public int Quantity { get; init; }
}
