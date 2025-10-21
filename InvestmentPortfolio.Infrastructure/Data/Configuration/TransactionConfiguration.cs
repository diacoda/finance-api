namespace InvestmentPortfolio.Infrastructure.Data.Configurations;

using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    private Symbol CreateSymbolFromDbString(string dbValue)
    {
        var parts = dbValue.Split('|');
        if (parts.Length != 2)
            throw new InvalidOperationException($"Invalid symbol format in DB: {dbValue}");
        return new Symbol(parts[0], parts[1]);
    }

    public void Configure(EntityTypeBuilder<Transaction> b)
    {
        b.HasKey(t => t.Id);

        var symbolConverter = new ValueConverter<Symbol, string>(
            v => $"{v.Value}|{v.Currency}",         // to db
            v => CreateSymbolFromDbString(v)        // from db
        );

        var quantityConverter = new ValueConverter<Quantity, decimal>(
            v => v.Value,
            v => new Quantity(v)
        );

        var moneyConverter = new ValueConverter<Money, decimal>(
            v => v.Amount,
            v => new Money(v)
        );

        b.Property(t => t.Symbol)
         .HasConversion(symbolConverter)
         .IsRequired();

        b.Property(t => t.Type)
         .IsRequired();

        b.Property(t => t.Quantity)
         .HasConversion(quantityConverter)
         .IsRequired();

        b.Property(t => t.Price)
         .HasConversion(moneyConverter)
         .IsRequired();

        b.Property(t => t.Fees)
         .HasConversion(moneyConverter)
         .IsRequired();

        b.Property(t => t.OccurredAt)
         .IsRequired();

        b.HasOne(t => t.Account)
         .WithMany(a => a.Transactions)
         .HasForeignKey(t => t.AccountId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
