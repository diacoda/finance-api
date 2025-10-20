using InvestmentPortfolio.Application.Contracts.Requests;
using InvestmentPortfolio.Application.DTOs;

namespace InvestmentPortfolio.Application.Interfaces;

public interface IPriceService
{
    Task<PriceDto> UpdatePriceAsync(string symbolValue, UpdatePriceRequest request, CancellationToken ct);
    Task<PriceDto> FetchAndUpsertFromProviderAsync(UpsertPriceProviderRequest request, CancellationToken ct);
    Task<PriceDto?> GetPriceAsync(string symbolValue, DateOnly date, CancellationToken ct);
    Task<List<PriceDto>> GetAllPricesForSymbolAsync(string symbolValue, CancellationToken ct);
    Task<bool> DeletePriceAsync(string symbolValue, DateOnly date, CancellationToken ct);
    Task<List<PriceDto>> GetAllPricesByDateAsync(DateOnly date, CancellationToken ct);
}