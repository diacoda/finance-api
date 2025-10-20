namespace InvestmentPortfolio.Infrastructure.Data.Configurations;

using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public class HoldingConfiguration : IEntityTypeConfiguration<Holding>
{
    private Symbol CreateSymbolFromDbString(string dbValue)
    {
        var parts = dbValue.Split('|');
        if (parts.Length != 2)
            throw new InvalidOperationException($"Invalid symbol format in DB: {dbValue}");
        return new Symbol(parts[0], parts[1]);
    }

    public void Configure(EntityTypeBuilder<Holding> builder)
    {
        // Symbol converter: stores as "VALUE|CURRENCY"
        var symbolConverter = new ValueConverter<Symbol, string>(
            v => $"{v.Value}|{v.Currency}",         // to db
            v => CreateSymbolFromDbString(v)        // from db
        );

        var quantityConverter = new ValueConverter<Quantity, decimal>(
            v => v.Value,
            v => new Quantity(v)
        );

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Symbol)
            .HasConversion(symbolConverter)
            .IsRequired()
            .HasMaxLength(24);

        builder.Property(h => h.Quantity)
            .HasConversion(quantityConverter)
            .HasColumnType("REAL")
            .IsRequired();

        builder.Property(h => h.AccountId).IsRequired();
    }
}
