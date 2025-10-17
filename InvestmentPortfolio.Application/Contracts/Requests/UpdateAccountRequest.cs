namespace InvestmentPortfolio.Application.Contracts.Requests;

public sealed class UpdateAccountRequest
{
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
}