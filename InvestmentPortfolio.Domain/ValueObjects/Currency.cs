namespace InvestmentPortfolio.Domain.ValueObjects;

public sealed record Currency
{
    public string Code { get; }

    public Currency(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new System.ArgumentException("Currency code is required.", nameof(code));

        code = code.Trim().ToUpperInvariant();

        if (code.Length != 3)
            throw new System.ArgumentException("Currency code must be 3 characters (ISO 4217).", nameof(code));

        Code = code;
    }
}
