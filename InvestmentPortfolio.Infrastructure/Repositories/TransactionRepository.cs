namespace InvestmentPortfolio.Infrastructure.Repositories;

using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context;
    public TransactionRepository(AppDbContext context) => _context = context;

    public async Task<Transaction> AddAsync(Transaction tx, CancellationToken ct = default)
    {
        await _context.Transactions.AddAsync(tx, ct);
        await _context.SaveChangesAsync(ct);
        return tx;
    }

    public async Task<Transaction?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Transactions.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IEnumerable<Transaction>> GetByAccountAsync(int accountId, CancellationToken ct = default)
    {
        return await _context.Transactions
                             .AsNoTracking()
                             .Where(t => t.AccountId == accountId)
                             .ToListAsync(ct);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default) => await _context.SaveChangesAsync(ct);
}
