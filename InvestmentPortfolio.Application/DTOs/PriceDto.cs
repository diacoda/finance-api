using InvestmentPortfolio.Domain.Enums;

namespace InvestmentPortfolio.Application.DTOs;

public class PriceDto
{
    public string Symbol { get; set; } = default!;
    public DateOnly Date { get; set; }
    public decimal Close { get; set; }
}