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

    public async Task<PriceDto> UpsertPriceAsync(UpsertPriceRequest request, CancellationToken ct)
    {
        var symbol = _symbols
            .FirstOrDefault(s => s.Value.Equals(request.Symbol, StringComparison.OrdinalIgnoreCase));

        if (symbol is null)
            throw new ArgumentException($"Symbol '{request.Symbol}' is not in the accepted symbols list.");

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

}