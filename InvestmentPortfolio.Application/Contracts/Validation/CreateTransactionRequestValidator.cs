using FluentValidation;
using InvestmentPortfolio.Application.Contracts.Requests;

public class CreateTransactionRequestValidator : AbstractValidator<CreateTransactionRequest>
{
    private static readonly string[] AllowedTypes = { "Buy", "Sell", "Dividend", "TransferIn", "TransferOut" };

    public CreateTransactionRequestValidator()
    {
        RuleFor(x => x.AccountId)
            .GreaterThan(0)
            .WithMessage("AccountId must be a positive integer.");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Type is required.")
            .Must(t => AllowedTypes.Contains(t))
            .WithMessage($"Type must be one of: {string.Join(", ", AllowedTypes)}");

        When(x => x.Type == "Buy" || x.Type == "Sell", () =>
        {
            RuleFor(x => x.Symbol)
                .NotEmpty().WithMessage("Symbol is required for Buy/Sell transactions.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be positive for Buy/Sell transactions.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be positive for Buy/Sell transactions.");
        });

        When(x => x.Type == "Dividend" || x.Type == "TransferIn" || x.Type == "TransferOut", () =>
        {
            RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");
        });

        RuleFor(x => x.Fees)
            .GreaterThanOrEqualTo(0).WithMessage("Fees cannot be negative.");

        RuleFor(x => x.OccurredAt)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("OccurredAt cannot be in the future.");
    }
}
