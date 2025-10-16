namespace InvestmentPortfolio.Domain.ValueObjects;

public sealed class AccountName : IEquatable<AccountName>
{
    public string Value { get; }

    public AccountName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Account name is required.", nameof(value));

        var normalized = value.Trim();
        if (normalized.Length > 100)
            throw new ArgumentException("Account name is too long (max 100).", nameof(value));

        Value = normalized;
    }

    public override string ToString() => Value;

    public bool Equals(AccountName? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => obj is AccountName n && Equals(n);
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);
}
