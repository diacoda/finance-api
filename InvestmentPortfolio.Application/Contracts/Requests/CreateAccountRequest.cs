namespace InvestmentPortfolio.Application.Contracts.Requests;

public sealed class CreateAccountRequest
{
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
}
