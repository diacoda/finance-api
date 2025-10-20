using System;
using System.Threading.Tasks;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.Interfaces;
using InvestmentPortfolio.Domain.ValueObjects;
using InvestmentPortfolio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace InvestmentPortfolio.Infrastructure.Repositories;


public class PriceRepository : IPriceRepository
{
    private readonly AppDbContext _db;

    public PriceRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Price?> GetAsync(Symbol symbol, DateOnly date)
    {
        return await _db.Prices.FirstOrDefaultAsync(x => x.Symbol == symbol && x.Date == date);
    }

    public async Task SaveAsync(Price price)
    {
        _db.Prices.Add(price);
        await _db.SaveChangesAsync();
    }
}