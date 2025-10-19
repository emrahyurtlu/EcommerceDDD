namespace ECommerce.Domain.ValueObjects;

/// <summary>
/// Money with currency. Arithmetic guards against currency mismatch.
/// </summary>
public sealed record Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency = "USD") => new(0m, currency);

    public Money Add(Money other)
    {
        if (Currency != other.Currency) throw new InvalidOperationException("Currency mismatch");
        return this with { Amount = Amount + other.Amount };
    }

    public Money Multiply(int qty) => this with { Amount = Amount * qty };
}