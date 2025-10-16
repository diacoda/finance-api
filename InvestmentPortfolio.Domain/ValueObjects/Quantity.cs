namespace InvestmentPortfolio.Domain.ValueObjects;

public sealed class Quantity : IEquatable<Quantity>
{
    public decimal Value { get; }

    public Quantity(decimal value)
    {
        if (value <= 0m)
            throw new ArgumentOutOfRangeException(nameof(value), "Quantity must be positive.");

        // Allow fractional shares with sane precision
        Value = decimal.Round(value, 6);
    }

    public override string ToString() => Value.ToString("G", System.Globalization.CultureInfo.InvariantCulture);

    public bool Equals(Quantity? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => obj is Quantity q && Equals(q);
    public override int GetHashCode() => Value.GetHashCode();
}