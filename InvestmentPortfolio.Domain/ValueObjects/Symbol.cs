namespace InvestmentPortfolio.Domain.ValueObjects;

public sealed class Symbol : IEquatable<Symbol>
{
    public string Value { get; }

    public Symbol(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Symbol is required.", nameof(value));

        var normalized = value.Trim().ToUpperInvariant();
        if (normalized.Length > 20)
            throw new ArgumentException("Symbol is too long (max 20).", nameof(value));

        Value = normalized;
    }

    public override string ToString() => Value;

    public bool Equals(Symbol? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => obj is Symbol s && Equals(s);
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);
}
