using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace InvestmentPortfolio.Infrastructure.Data.Configurations;

public class PriceConfiguration : IEntityTypeConfiguration<Price>
{
    private Symbol CreateSymbolFromDbString(string dbValue)
    {
        var parts = dbValue.Split('|');
        if (parts.Length != 2)
            throw new InvalidOperationException($"Invalid symbol format in DB: {dbValue}");
        return new Symbol(parts[0], parts[1]);
    }
    public void Configure(EntityTypeBuilder<Price> builder)
    {
        // Symbol converter: stores as "VALUE|CURRENCY"
        var symbolConverter = new ValueConverter<Symbol, string>(
            v => $"{v.Value}|{v.Currency}",         // to db
            v => CreateSymbolFromDbString(v)        // from db
        );

        // Currency converter: stores as string (ISO code)
        var currencyConverter = new ValueConverter<Currency, string>(
            v => v.Code,       // to db
            v => new Currency(v) // from db
        );

        builder.HasKey(p => new { p.Symbol, p.Date });

        builder.Property(p => p.Symbol)
            .HasConversion(symbolConverter)
            .IsRequired()
            .HasMaxLength(24); // e.g., "AAPL|USD" fits in 24 chars

        builder.Property(p => p.Date)
            .IsRequired();

        builder.Property(p => p.Value)
            .HasColumnType("decimal(18,6)")
            .IsRequired();

        builder.Property(p => p.Currency)
            .HasConversion(currencyConverter)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(p => p.Source)
            .IsRequired();

        builder.Property(p => p.CreatedAtUtc)
            .IsRequired();
    }
}
