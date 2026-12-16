
namespace library.SharedKernel.ValueObjects;

public sealed record Currency
{
    public string Code { get; }

    public Currency(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Currency code cannot be empty.", nameof(code));

        Code = code.ToUpperInvariant();
    }
}
