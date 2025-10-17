namespace InvestmentPortfolio.Application.Contracts.Validation;

using FluentValidation;
using InvestmentPortfolio.Application.Contracts.Requests;

public class AddHoldingRequestValidator : AbstractValidator<AddHoldingRequest>
{
    public AddHoldingRequestValidator()
    {
        RuleFor(x => x.Symbol).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Quantity).GreaterThan(0m);
    }
}