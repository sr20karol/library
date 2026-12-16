
namespace library.SharedKernel.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }
    public Currency Currency { get; }

    public Money(decimal amount, Currency currency)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative.", nameof(amount));

        Currency = currency ?? throw new ArgumentNullException(nameof(currency));
        Amount = amount;
    }
}
