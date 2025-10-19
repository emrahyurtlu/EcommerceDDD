namespace ECommerce.Domain.ValueObjects;

/// <summary>
/// Email value object with simple format guard (for demo).
/// </summary>
public sealed record Email(string Value)
{
    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            throw new ArgumentException("Invalid email", nameof(value));
        return new(value.Trim());
    }
}
