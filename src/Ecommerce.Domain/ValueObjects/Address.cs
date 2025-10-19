namespace ECommerce.Domain.ValueObjects;

/// <summary>
/// Shipping/billing address.
/// </summary>
public sealed record Address(string Line1, string City, string State, string Zip, string Country);