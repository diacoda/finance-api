namespace InvestmentPortfolio.Application.Interfaces;

using InvestmentPortfolio.Application.DTOs;

public interface IAccountReadService
{
    Task<IEnumerable<AccountDto>> GetAllAsync(CancellationToken ct = default);
    Task<AccountDto?> GetByIdAsync(int id, CancellationToken ct = default);
}