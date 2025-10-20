using InvestmentPortfolio.Application.Contracts.Requests;
using InvestmentPortfolio.Application.DTOs;

namespace InvestmentPortfolio.Application.Interfaces;

public interface IPriceService
{
    Task<PriceDto> UpsertPriceAsync(UpsertPriceRequest request, CancellationToken ct);
    Task<PriceDto> FetchAndUpsertFromProviderAsync(UpsertPriceProviderRequest request, CancellationToken ct);
}