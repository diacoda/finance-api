namespace InvestmentPortfolio.Application.DTOs;

public record FetchPricesDto(
    DateOnly Date,
    List<string> Fetched,
    List<string> Skipped,
    List<string> Errors
);
