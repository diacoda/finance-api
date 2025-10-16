namespace InvestmentPortfolio.Application.Mappers;

using InvestmentPortfolio.Application.DTOs;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;

public static class AccountMapper
{
    public static AccountDto ToDto(Account account) => new AccountDto
    {
        Id = account.Id,
        Name = account.Name.Value,
        Type = account.Type.ToString(),
        Holdings = account.Holdings?.Select(HoldingMapper.ToDto).ToList() ?? new()
    };

    public static Account ToEntity(AccountDto dto) => new Account(
        new AccountName(dto.Name),
        Enum.Parse<Domain.Enums.AccountType>(dto.Type)
    );
}
