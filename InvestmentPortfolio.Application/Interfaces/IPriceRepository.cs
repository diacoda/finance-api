namespace InvestmentPortfolio.Application.Interfaces;

using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;

public interface IPriceRepository
{
    Task<Price?> GetAsync(Symbol symbol, DateOnly date);
    Task SaveAsync(Price price);
    Task UpsertAsync(Price price);
}