namespace InvestmentPortfolio.Infrastructure.Queries;

using InvestmentPortfolio.Application.DTOs;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class AccountReadService : IAccountReadService
{
    private readonly AppDbContext _db;
    public AccountReadService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<AccountDto>> GetAllAsync(CancellationToken ct = default)
    {
        // Pure projection; no aggregates materialized
        return await _db.Accounts
            .AsNoTracking()
            .Select(a => new AccountDto
            {
                Id = a.Id,
                Name = a.Name.Value,
                Type = a.Type.ToString(),
                Holdings = a.Holdings.Select(h => new HoldingDto
                {
                    Id = h.Id,
                    AccountId = h.AccountId,
                    Symbol = h.Symbol.Value,
                    Quantity = h.Quantity.Value
                }).ToList()
            })
            .ToListAsync(ct);
    }

    public async Task<AccountDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _db.Accounts
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AccountDto
            {
                Id = a.Id,
                Name = a.Name.Value,
                Type = a.Type.ToString(),
                Holdings = a.Holdings.Select(h => new HoldingDto
                {
                    Id = h.Id,
                    AccountId = h.AccountId,
                    Symbol = h.Symbol.Value,
                    Quantity = h.Quantity.Value
                }).ToList()
            })
            .FirstOrDefaultAsync(ct);
    }
}
