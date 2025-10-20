using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.Interfaces;
using InvestmentPortfolio.Domain.ValueObjects;


namespace InvestmentPortfolio.Application.Commands;


public class FetchDailyPricesCommand
{
    private readonly IEnumerable<IPriceProvider> _providers;
    private readonly IPriceRepository _repository;
    private readonly IMarketCalendar _calendar;
    private readonly List<Symbol> _symbols;

    public FetchDailyPricesCommand(
        IEnumerable<IPriceProvider> providers,
        IPriceRepository repository,
        IMarketCalendar calendar,
        List<Symbol> symbols
        )
    {
        _providers = providers;
        _repository = repository;
        _calendar = calendar;
        _symbols = symbols;
    }

    /// <summary>
    /// Fetch prices for provided symbols for the given date. If allowMarketClosed = true then
    /// the command will still run for closed markets (useful for on-demand historical fetches).
    /// </summary>
    public async Task ExecuteAsync(DateOnly date, bool allowMarketClosed = false)
    {
        // Skip if market is closed and not explicitly allowed
        if (!_calendar.IsMarketOpen(date) && !allowMarketClosed)
            return;

        foreach (var symbol in _symbols)
        {
            // Skip if price already exists
            var existing = await _repository.GetAsync(symbol, date);
            if (existing != null)
                continue;

            // Pick provider by name: Yahoo for .TO symbols, any other name for the rest
            string providerName = symbol.Value.EndsWith(".TO", StringComparison.OrdinalIgnoreCase)
                ? "Yahoo"
                : "Memory";

            var provider = _providers.SingleOrDefault(p => p.ProviderName.Equals(providerName, StringComparison.OrdinalIgnoreCase));
            if (provider == null)
                throw new ApplicationException($"No price provider found for symbol {symbol.Value} with provider {providerName}");

            try
            {
                var price = await provider.GetPriceAsync(symbol, date);
                if (price != null)
                {
                    var toSave = price with { Source = provider.ProviderName };
                    await _repository.SaveAsync(toSave);
                }
            }
            catch
            {
                // Optionally log; do not fail the whole fetch
            }
        }
    }

}