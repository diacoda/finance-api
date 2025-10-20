using InvestmentPortfolio.Application.Contracts.Requests;
using InvestmentPortfolio.Application.DTOs;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.Interfaces;
using InvestmentPortfolio.Domain.ValueObjects;

namespace InvestmentPortfolio.Application.Services;

public class PriceService : IPriceService
{
    private readonly IPriceRepository _repository;
    private readonly List<Symbol> _symbols;
    private readonly IEnumerable<IPriceProvider> _providers;

    public PriceService(
        IPriceRepository repository,
        List<Symbol> symbols,
        IEnumerable<IPriceProvider> providers
        )
    {
        _repository = repository;
        _symbols = symbols;
        _providers = providers;
    }

    public async Task<PriceDto> UpdatePriceAsync(string symbolValue, UpdatePriceRequest request, CancellationToken ct)
    {
        var symbol = _symbols
            .FirstOrDefault(s => s.Value.Equals(symbolValue, StringComparison.OrdinalIgnoreCase));

        if (symbol is null)
            throw new ArgumentException($"Symbol '{symbolValue}' is not in the accepted symbols list.");

        var price = new Price(
            symbol,
            request.Date,
            request.Close,
            new Currency(symbol.Currency),
            "Manual Entry"
        );

        await _repository.UpsertAsync(price);

        return new PriceDto
        {
            Symbol = price.Symbol.Value,
            Date = price.Date,
            Close = price.Value
        };
    }

    public async Task<PriceDto> FetchAndUpsertFromProviderAsync(UpsertPriceProviderRequest request, CancellationToken ct)
    {
        // Validate symbol exists
        var symbol = _symbols
            .FirstOrDefault(s => s.Value.Equals(request.Symbol, StringComparison.OrdinalIgnoreCase));

        if (symbol is null)
            throw new ArgumentException($"Symbol '{request.Symbol}' is not in the accepted symbols list.");

        // Select provider based on symbol
        string providerName = symbol.Value.EndsWith(".TO", StringComparison.OrdinalIgnoreCase)
            ? "Yahoo"
            : "Memory";

        var provider = _providers.SingleOrDefault(p =>
            p.ProviderName.Equals(providerName, StringComparison.OrdinalIgnoreCase));

        if (provider == null)
            throw new InvalidOperationException($"No price provider found with name '{providerName}' for {symbol.Value} ({symbol.Exchange}).");

        // Fetch price
        var fetchedPrice = await provider.GetPriceAsync(symbol, request.Date);

        if (fetchedPrice is null || fetchedPrice.Value <= 0)
            throw new InvalidOperationException($"Price provider '{providerName}' did not return a valid price for {symbol.Value} on {request.Date}.");

        // Prepare price to upsert
        var priceToUpsert = new Price(
            symbol,
            request.Date,
            fetchedPrice.Value,
            new Currency(symbol.Currency),
            providerName
        );

        // Upsert the price
        await _repository.UpsertAsync(priceToUpsert);

        // Return DTO
        return new PriceDto
        {
            Symbol = priceToUpsert.Symbol.Value,
            Date = priceToUpsert.Date,
            Close = priceToUpsert.Value
        };
    }

    public async Task<PriceDto?> GetPriceAsync(string symbolValue, DateOnly date, CancellationToken ct)
    {
        var symbol = _symbols.FirstOrDefault(s => s.Value.Equals(symbolValue, StringComparison.OrdinalIgnoreCase));
        if (symbol is null)
            throw new ArgumentException($"Symbol '{symbolValue}' is not in the accepted symbols list.");

        var price = await _repository.GetAsync(symbol, date);
        if (price is null) return null;

        return new PriceDto
        {
            Symbol = price.Symbol.Value,
            Date = price.Date,
            Close = price.Value
        };
    }

    public async Task<List<PriceDto>> GetAllPricesForSymbolAsync(string symbolValue, CancellationToken ct)
    {
        var symbol = _symbols.FirstOrDefault(s => s.Value.Equals(symbolValue, StringComparison.OrdinalIgnoreCase));
        if (symbol is null)
            throw new ArgumentException($"Symbol '{symbolValue}' is not in the accepted symbols list.");

        var prices = await _repository.GetAllForSymbolAsync(symbol);

        return prices.Select(p => new PriceDto
        {
            Symbol = p.Symbol.Value,
            Date = p.Date,
            Close = p.Value
        }).ToList();
    }

    public async Task<bool> DeletePriceAsync(string symbolValue, DateOnly date, CancellationToken ct)
    {
        var symbol = _symbols.FirstOrDefault(s => s.Value.Equals(symbolValue, StringComparison.OrdinalIgnoreCase));
        if (symbol is null)
            throw new ArgumentException($"Symbol '{symbolValue}' is not in the accepted symbols list.");

        return await _repository.DeleteAsync(symbol, date);
    }

    public async Task<List<PriceDto>> GetAllPricesByDateAsync(DateOnly date, CancellationToken ct)
    {
        var prices = await _repository.GetAllByDateAsync(date);

        // Build a lookup by symbol name
        var priceMap = prices.ToDictionary(p => p.Symbol.Value, StringComparer.OrdinalIgnoreCase);

        // Map symbols to DTOs
        return _symbols.Select(s =>
        {
            if (priceMap.TryGetValue(s.Value, out var p))
            {
                return new PriceDto
                {
                    Symbol = s.Value,
                    Date = p.Date,
                    Close = p.Value
                };
            }

            return new PriceDto
            {
                Symbol = s.Value,
                Date = date,
                Close = 0 // or null if you later switch to nullable decimal
            };
        }).ToList();
    }


    /*
    public async Task<Dictionary<string, decimal>> GetValuationByAssetClassAsync(CancellationToken ct)
    {
        var result = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        foreach (var symbol in _symbols)
        {
            var prices = await _repository.GetAllForSymbolAsync(symbol);
            if (prices.Count == 0) continue;

            var latest = prices.OrderByDescending(p => p.Date).First();

            if (!result.ContainsKey(symbol.AssetClass.ToString()))
                result[symbol.AssetClass.ToString()] = 0;

            result[symbol.AssetClass.ToString()] += latest.Value;
        }

        return result;
    }
    */
}