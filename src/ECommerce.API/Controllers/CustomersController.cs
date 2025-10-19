using ECommerce.Application.Customers;
using ECommerce.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;
    public CustomersController(ICustomerService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto, CancellationToken ct)
    {
        Address? addr = dto.DefaultShippingAddress is null ? null
            : new Address(dto.DefaultShippingAddress.Line1, dto.DefaultShippingAddress.City,
                          dto.DefaultShippingAddress.State, dto.DefaultShippingAddress.Zip,
                          dto.DefaultShippingAddress.Country);

        var id = await _service.CreateAsync(dto.FirstName, dto.MiddleName, dto.Surname, dto.Email, addr, ct);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpGet("{id:guid}")]
    public IActionResult Get(Guid id) => Ok(new { id });

    [HttpPut("{id:guid}/name")]
    public async Task<IActionResult> UpdateName(Guid id, [FromBody] UpdateNameDto dto, CancellationToken ct)
    {
        await _service.UpdateNameAsync(id, dto.FirstName, dto.MiddleName, dto.Surname, ct);
        return NoContent();
    }

    [HttpPut("{id:guid}/email")]
    public async Task<IActionResult> ChangeEmail(Guid id, [FromBody] ChangeEmailDto dto, CancellationToken ct)
    {
        await _service.ChangeEmailAsync(id, dto.Email, ct);
        return NoContent();
    }
}

public sealed class CreateCustomerDto
{
    public string FirstName { get; init; } = default!;
    public string? MiddleName { get; init; }
    public string Surname { get; init; } = default!;
    public string Email { get; init; } = default!;
    public AddressDto? DefaultShippingAddress { get; init; }
}

public sealed class UpdateNameDto
{
    public string FirstName { get; init; } = default!;
    public string? MiddleName { get; init; }
    public string Surname { get; init; } = default!;
}

public sealed class ChangeEmailDto { public string Email { get; init; } = default!; }

public sealed class AddressDto
{
    public string Line1 { get; init; } = default!;
    public string City { get; init; } = default!;
    public string State { get; init; } = default!;
    public string Zip { get; init; } = default!;
    public string Country { get; init; } = "US";
}
