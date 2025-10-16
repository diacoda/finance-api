namespace InvestmentPortfolio.Application.DTOs;

public class HoldingDto
{
    public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public decimal Quantity { get; set; } // <-- decimal now
    public int AccountId { get; set; }
}