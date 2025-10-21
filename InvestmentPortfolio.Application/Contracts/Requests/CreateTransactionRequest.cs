namespace InvestmentPortfolio.Application.Contracts.Requests;

public class CreateTransactionRequest
{
    public int AccountId { get; set; }
    public string Type { get; set; } = default!; // "Buy", "Sell", "Dividend", "TransferIn", "TransferOut"
    public string? Symbol { get; set; }
    public decimal Quantity { get; set; } // decimals for fractional shares
    public decimal Price { get; set; } // per share price (0 for dividends/transfers if not applicable)
    public decimal Fees { get; set; } = 0m;
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}