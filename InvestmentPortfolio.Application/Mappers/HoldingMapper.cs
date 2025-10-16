namespace InvestmentPortfolio.Application.Mappers;

using InvestmentPortfolio.Application.DTOs;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;

public static class HoldingMapper
{
    public static HoldingDto ToDto(Holding holding) => new HoldingDto
    {
        Id = holding.Id,
        Symbol = holding.Symbol.Value,
        Quantity = holding.Quantity.Value,
        AccountId = holding.AccountId
    };

    // NOTE: We create a Holding using aggregate semantics.
    // To keep compatibility with existing services/repo signatures, we instantiate Holding here,
    // but HoldingRepository will persist via the Account aggregate (see infra changes).
    public static Holding ToEntity(HoldingDto dto) =>
        new Holding(dto.AccountId, new Symbol(dto.Symbol), new Quantity(dto.Quantity));
}