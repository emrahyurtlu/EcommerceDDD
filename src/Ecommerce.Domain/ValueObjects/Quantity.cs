namespace ECommerce.Domain.ValueObjects;

/// <summary>
/// Positive quantity wrapper.
/// </summary>
public sealed record Quantity(int Value)
{
    public static Quantity Create(int value)
    {
        if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value));
        return new(value);
    }
}