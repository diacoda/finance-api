namespace InvestmentPortfolio.Application.DTOs;

public class AccountDto
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public string Type { get; set; } = String.Empty;
    public List<HoldingDto> Holdings { get; set; } = new();
}