namespace InvestmentPortfolio.Application.Interfaces;

using InvestmentPortfolio.Domain.Entities;

public interface ITransactionRepository
{
    Task<Transaction> AddAsync(Transaction tx, CancellationToken ct = default);
    Task<Transaction?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<Transaction>> GetByAccountAsync(int accountId, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}