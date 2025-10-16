namespace InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Domain.Entities;

public interface IAccountRepository
{
    Task<IEnumerable<Account>> GetAllAsync(CancellationToken ct = default);
    Task<Account?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Account> AddAsync(Account account, CancellationToken ct = default);
    Task<Account?> UpdateAsync(Account account, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    // Minimal UoW-style commit; keeps invariants in aggregate and persistence here
    Task<int> SaveChangesAsync(CancellationToken ct = default);

}
