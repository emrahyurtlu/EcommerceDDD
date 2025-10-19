using ECommerce.Application.Products;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    public ProductsController(IProductService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto, CancellationToken ct)
    {
        var id = await _service.CreateAsync(dto.Sku, dto.Name, dto.Price, dto.Currency ?? "USD", dto.CategoryId, ct);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpGet("{id:guid}")]
    public IActionResult Get(Guid id) => Ok(new { id });

    [HttpPut("{id:guid}/name")]
    public async Task<IActionResult> Rename(Guid id, [FromBody] RenameProductDto dto, CancellationToken ct)
    {
        await _service.RenameAsync(id, dto.Name, ct);
        return NoContent();
    }

    [HttpPut("{id:guid}/price")]
    public async Task<IActionResult> Reprice(Guid id, [FromBody] RepriceProductDto dto, CancellationToken ct)
    {
        await _service.RepriceAsync(id, dto.Price, dto.Currency ?? "USD", ct);
        return NoContent();
    }

    [HttpPut("{id:guid}/sku")]
    public async Task<IActionResult> UpdateSku(Guid id, [FromBody] UpdateSkuDto dto, CancellationToken ct)
    {
        await _service.UpdateSkuAsync(id, dto.Sku, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        await _service.DeactivateAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/reactivate")]
    public async Task<IActionResult> Reactivate(Guid id, CancellationToken ct)
    {
        await _service.ReactivateAsync(id, ct);
        return NoContent();
    }
}

public sealed class CreateProductDto
{
    public string Sku { get; init; } = default!;
    public string Name { get; init; } = default!;
    public decimal Price { get; init; }
    public string? Currency { get; init; }
    public Guid CategoryId { get; init; }
}

public sealed class RenameProductDto { public string Name { get; init; } = default!; }
public sealed class RepriceProductDto { public decimal Price { get; init; } public string? Currency { get; init; } }
public sealed class UpdateSkuDto { public string Sku { get; init; } = default!; }
