using System.Collections.Generic;
using System.Threading.Tasks;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Domain.ValueObjects;

namespace InvestmentPortfolio.Infrastructure.Pricing;

public class InMemoryPriceProvider : IPriceProvider
{
    private readonly Dictionary<string, decimal> _prices;
    public string ProviderName { get; } = "Memory";

    public InMemoryPriceProvider(IEnumerable<Symbol> symbols)
    {
        // Initialize prices for all symbols; you can assign default/mock prices
        _prices = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var symbol in symbols)
        {
            // Example default prices; you can customize or load from another source
            _prices[symbol.Value] = symbol.Value switch
            {
                "TDB901" => 150.12m,
                "TDB902" => 43.25m,
                "TDB911" => 22.25m,
                _ => 100m // default mock price
            };
        }
    }

    public Task<Price?> GetPriceAsync(Symbol symbol, DateOnly date)
    {
        if (!_prices.TryGetValue(symbol.Value, out var value))
        {
            // Could return null or throw; here we return null if not found
            return Task.FromResult<Price?>(null);
        }

        var price = new Price(symbol, date, value, new Currency(symbol.Currency), ProviderName);
        return Task.FromResult(price);
    }
}
