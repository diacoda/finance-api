namespace InvestmentPortfolio.Infrastructure.Data.Configurations;

using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public class HoldingConfiguration : IEntityTypeConfiguration<Holding>
{
    public void Configure(EntityTypeBuilder<Holding> b)
    {
        var symbolConverter = new ValueConverter<Symbol, string>(v => v.Value, v => new Symbol(v));
        var quantityConverter = new ValueConverter<Quantity, decimal>(v => v.Value, v => new Quantity(v));

        b.HasKey(h => h.Id);

        b.Property(h => h.Symbol)
         .HasConversion(symbolConverter)
         .IsRequired();

        b.Property(h => h.Quantity)
         .HasConversion(quantityConverter)
         .HasColumnType("REAL") // prefer numeric affinity in SQLite
         .IsRequired();

        b.Property(h => h.AccountId).IsRequired();
    }
}