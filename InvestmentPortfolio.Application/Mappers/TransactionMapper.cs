namespace InvestmentPortfolio.Application.Mappers;

using InvestmentPortfolio.Application.DTOs;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;

public static class TransactionMapper
{
    public static TransactionDto ToDto(Transaction entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        return new TransactionDto
        {
            Id = entity.Id,
            AccountId = entity.AccountId,
            Type = entity.Type,
            Symbol = entity.Symbol.Value,
            Quantity = entity.Quantity.Value,
            Price = entity.Price.Amount,
            Fees = entity.Fees.Amount,
            Date = DateOnly.FromDateTime(entity.OccurredAt)
        };
    }

    public static Transaction ToEntity(TransactionDto dto)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));

        return Transaction.Create(
            dto.AccountId,
            dto.Type,
            dto.Symbol ?? throw new ArgumentNullException(nameof(dto.Symbol)),
            dto.Quantity,
            dto.Price,
            dto.Fees,
            dto.Date.ToDateTime(new TimeOnly(0, 0, 0))
        );
    }
}
