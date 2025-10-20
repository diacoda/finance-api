using InvestmentPortfolio.Domain.Enums;
using InvestmentPortfolio.Domain.ValueObjects;

namespace InvestmentPortfolio.Domain.Entities;

public sealed record Price
(
    Symbol Symbol,
    DateOnly Date,
    decimal Value,
    Currency Currency,   // NEW
    string Source
)
{
    public DateTimeOffset CreatedAtUtc { get; init; } = DateTimeOffset.UtcNow;
}