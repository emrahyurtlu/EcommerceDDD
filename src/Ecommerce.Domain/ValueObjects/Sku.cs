namespace ECommerce.Domain.ValueObjects;

/// <summary>
/// Product stock-keeping unit.
/// </summary>
public sealed record Sku(string Value) { public override string ToString() => Value; }