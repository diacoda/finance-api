using System.Threading.Tasks;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;


namespace InvestmentPortfolio.Domain.Interfaces;


public interface IPriceRepository
{
    Task<Price?> GetAsync(Symbol symbol, DateOnly date);
    Task SaveAsync(Price price);
}