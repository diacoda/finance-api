namespace InvestmentPortfolio.Application.Interfaces;

using InvestmentPortfolio.Application.DTOs;

public interface ITransactionService
{
    Task<TransactionDto> CreateTransactionAsync(TransactionDto dto, CancellationToken ct = default);
    Task<TransactionDto?> GetTransactionByIdAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<TransactionDto>> GetTransactionsByAccountAsync(int accountId, CancellationToken ct = default);
}
