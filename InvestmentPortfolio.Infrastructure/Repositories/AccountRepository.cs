namespace InvestmentPortfolio.Infrastructure.Repositories;

using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _context;
    public AccountRepository(AppDbContext context) => _context = context;

    public IEnumerable<Account> GetAll() =>
        _context.Accounts
                .Include(a => a.Holdings)
                .AsNoTracking()
                .ToList();

    public Account GetById(int id) =>
        _context.Accounts
                .Include(a => a.Holdings)
                .FirstOrDefault(a => a.Id == id)!;

    public Account Add(Account account)
    {
        _context.Accounts.Add(account);
        _context.SaveChanges();
        return account;
    }

    public Account Update(int id, Account account)
    {
        var existing = _context.Accounts.FirstOrDefault(a => a.Id == id);
        if (existing is null) return null!;

        // Rename & type change via domain methods/properties
        if (existing.Name.Value != account.Name.Value) existing.Rename(account.Name);
        if (existing.Type != account.Type) existing.GetType().GetProperty(nameof(existing.Type))!.SetValue(existing, account.Type);

        _context.SaveChanges();
        return existing;
    }

    public bool Delete(int id)
    {
        var account = _context.Accounts.Find(id);
        if (account is null) return false;

        _context.Accounts.Remove(account);
        _context.SaveChanges();
        return true;
    }

    public async Task<IEnumerable<Account>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Accounts
                      .Include(a => a.Holdings)
                      .AsNoTracking()
                      .ToListAsync(ct);

    public async Task<Account?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Accounts
                      .Include(a => a.Holdings)
                      .FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<Account> AddAsync(Account account, CancellationToken ct = default)
    {
        await _context.Accounts.AddAsync(account, ct);
        await _context.SaveChangesAsync(ct);
        return account;
    }

    public async Task<Account?> UpdateAsync(Account account, CancellationToken ct = default)
    {
        // `account` should be tracked; if not, attach it
        var tracked = await _context.Accounts
                                    .Include(a => a.Holdings)
                                    .FirstOrDefaultAsync(a => a.Id == account.Id, ct);
        if (tracked is null) return null;

        // no field copies needed; we assume caller mutated aggregate (Name/Type/Holdings)
        await _context.SaveChangesAsync(ct);
        return tracked;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await _context.Accounts.FindAsync(new object[] { id }, ct);
        if (existing is null) return false;

        _context.Accounts.Remove(existing);
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);


}
