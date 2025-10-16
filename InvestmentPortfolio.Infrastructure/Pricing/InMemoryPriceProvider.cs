namespace InvestmentPortfolio.Infrastructure.Pricing;

using InvestmentPortfolio.Domain.Pricing;
using InvestmentPortfolio.Domain.ValueObjects;

public class InMemoryPriceProvider : IPriceProvider
{
    private readonly Dictionary<string, decimal> _prices = new(StringComparer.OrdinalIgnoreCase)
    {
        ["VFV.TO"] = 150.12m,
        ["VCE.TO"] = 43.25m
    };

    public Money GetPrice(Symbol symbol, DateOnly asOf, string currency)
    {
        var price = _prices.TryGetValue(symbol.Value, out var p) ? p : 0m;
        return new Money(price, currency);
    }
}