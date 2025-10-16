namespace InvestmentPortfolio.Application.Features.Holdings.AddHolding;

using InvestmentPortfolio.Application.DTOs;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Application.Mappers;
using InvestmentPortfolio.Domain.ValueObjects;
using FluentValidation;

public class AddHoldingCommandHandler
{
    private readonly IAccountRepository _repo;
    private readonly IValidator<AddHoldingCommand> _validator;

    public AddHoldingCommandHandler(IAccountRepository repo, IValidator<AddHoldingCommand> validator)
    {
        _repo = repo;
        _validator = validator;
    }

    public async Task<HoldingDto> Handle(AddHoldingCommand command, CancellationToken ct = default)
    {
        await _validator.ValidateAndThrowAsync(command, ct);

        var account = await _repo.GetByIdAsync(command.AccountId, ct)
                      ?? throw new InvalidOperationException($"Account {command.AccountId} not found.");

        var holding = account.AddHolding(new Symbol(command.Symbol), new Quantity(command.Quantity));
        await _repo.SaveChangesAsync(ct);

        return HoldingMapper.ToDto(holding);
    }
}
