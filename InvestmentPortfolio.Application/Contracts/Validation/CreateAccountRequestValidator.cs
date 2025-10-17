namespace InvestmentPortfolio.Application.Contracts.Validation;

using FluentValidation;
using InvestmentPortfolio.Application.Contracts.Requests;

public class CreateAccountRequestValidator : AbstractValidator<CreateAccountRequest>
{
    public CreateAccountRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Type).NotEmpty();
    }
}