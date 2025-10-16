namespace InvestmentPortfolio.Application.Interfaces;

using InvestmentPortfolio.Application.DTOs;

public interface IAccountService
{
    Task<IEnumerable<AccountDto>> GetAllAccountsAsync(CancellationToken ct = default);
    Task<AccountDto?> GetAccountByIdAsync(int id, CancellationToken ct = default);
    Task<AccountDto> CreateAccountAsync(AccountDto dto, CancellationToken ct = default);
    Task<AccountDto?> UpdateAccountAsync(int id, AccountDto dto, CancellationToken ct = default);
    Task<bool> DeleteAccountAsync(int id, CancellationToken ct = default);

    // Holdings (aggregate-centric)
    Task<IEnumerable<HoldingDto>> GetHoldingsByAccountAsync(int accountId, CancellationToken ct = default);
    Task<HoldingDto> AddHoldingAsync(int accountId, string symbol, decimal quantity, CancellationToken ct = default);
    Task<HoldingDto?> UpdateHoldingAsync(int accountId, int holdingId, string? symbol, decimal? quantity, CancellationToken ct = default);
    Task<bool> RemoveHoldingAsync(int accountId, int holdingId, CancellationToken ct = default);
}