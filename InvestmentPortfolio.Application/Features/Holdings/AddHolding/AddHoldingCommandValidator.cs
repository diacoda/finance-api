namespace InvestmentPortfolio.Application.Features.Holdings.AddHolding;

using FluentValidation;

public class AddHoldingCommandValidator : AbstractValidator<AddHoldingCommand>
{
    public AddHoldingCommandValidator()
    {
        RuleFor(x => x.AccountId).GreaterThan(0);
        RuleFor(x => x.Symbol).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Quantity).GreaterThan(0m);
    }
}
