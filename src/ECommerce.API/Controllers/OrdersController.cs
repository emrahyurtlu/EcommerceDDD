using ECommerce.Application.Orders;
using ECommerce.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    public OrdersController(IOrderService service) => _service = service;

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutDto dto, CancellationToken ct)
    {
        var shipping = new Address(dto.Line1, dto.City, dto.State, dto.Zip, dto.Country ?? "US");
        var id = await _service.CheckoutAsync(dto.CustomerId, shipping, dto.Email, dto.Lines.Select(l => (l.ProductId, l.Price, l.Currency ?? "USD", l.Qty)), ct);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpGet("{id:guid}")]
    public IActionResult Get(Guid id) => Ok(new { id });

    [HttpPost("{id:guid}/paid")]
    public async Task<IActionResult> MarkPaid(Guid id, CancellationToken ct)
    {
        await _service.MarkPaidAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/shipped")]
    public async Task<IActionResult> MarkShipped(Guid id, CancellationToken ct)
    {
        await _service.MarkShippedAsync(id, ct);
        return NoContent();
    }
}

public sealed class CheckoutDto
{
    public Guid CustomerId { get; init; }
    public string Line1 { get; init; } = default!;
    public string City { get; init; } = default!;
    public string State { get; init; } = default!;
    public string Zip { get; init; } = default!;
    public string? Country { get; init; }
    public string Email { get; init; } = default!;
    public List<CheckoutLineDto> Lines { get; init; } = new();
}

public sealed class CheckoutLineDto
{
    public Guid ProductId { get; init; }
    public decimal Price { get; init; }
    public string? Currency { get; init; }
    public int Qty { get; init; }
}
