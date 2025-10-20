namespace InvestmentPortfolio.Domain.ValueObjects;

public sealed class Symbol : IEquatable<Symbol>
{
    public string Value { get; }
    public string Currency { get; } // ISO code, e.g., "CAD", "USD"
    public string Exchange { get; } // Exchange code, e.g., "TSX", "NYSE", "NASDAQ"

    public Symbol(string value, string currency = "CAD", string exchange = "TSX")
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Symbol is required.", nameof(value));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency is required.", nameof(currency));

        var normalized = value.Trim().ToUpperInvariant();
        if (normalized.Length > 20)
            throw new ArgumentException("Symbol is too long (max 20).", nameof(value));

        Value = normalized;
        Currency = currency.Trim().ToUpperInvariant();
        exchange = exchange.Trim().ToUpperInvariant();
    }

    public override string ToString() => $"{Value} ({Currency})";

    public bool Equals(Symbol? other) =>
        other is not null && Value == other.Value && Currency == other.Currency;

    public override bool Equals(object? obj) => obj is Symbol s && Equals(s);

    public override int GetHashCode() =>
        HashCode.Combine(StringComparer.Ordinal.GetHashCode(Value), StringComparer.Ordinal.GetHashCode(Currency));
}
