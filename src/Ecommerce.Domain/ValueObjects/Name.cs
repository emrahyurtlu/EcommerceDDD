namespace ECommerce.Domain.ValueObjects;

/// <summary>
/// Person full name. Immutable by design.
/// </summary>
public sealed record Name(string First, string? Middle, string Last)
{
    public static Name Create(string first, string? middle, string last)
    {
        if (string.IsNullOrWhiteSpace(first)) throw new ArgumentException("First name required", nameof(first));
        if (string.IsNullOrWhiteSpace(last)) throw new ArgumentException("Surname required", nameof(last));
        return new(first.Trim(), string.IsNullOrWhiteSpace(middle) ? null : middle.Trim(), last.Trim());
    }

    public override string ToString()
        => string.IsNullOrWhiteSpace(Middle) ? $"{First} {Last}" : $"{First} {Middle} {Last}";
}
