namespace InvestmentPortfolio.Application.Interfaces;

using InvestmentPortfolio.Domain.ValueObjects;
using InvestmentPortfolio.Domain.Entities;

public interface IPriceProvider
{
    /// <summary>
    /// Try get price for symbol for a given date. Return null if provider has no data.
    /// Implementations should not persist — they only retrieve.
    /// </summary>
    Task<Price?> GetPriceAsync(Symbol symbol, DateOnly date);


    /// <summary>
    /// Provider identifier used for auditing and storage.
    /// </summary>
    string ProviderName { get; }
}