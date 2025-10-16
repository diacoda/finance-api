namespace InvestmentPortfolio.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.Enums;
using InvestmentPortfolio.Domain.ValueObjects;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Account> Accounts { get; set; } = null!;
    public DbSet<Holding> Holdings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Value Converters
        var symbolConverter = new ValueConverter<Symbol, string>(v => v.Value, v => new Symbol(v));
        var quantityConverter = new ValueConverter<Quantity, decimal>(v => v.Value, v => new Quantity(v));
        var accountNameConverter = new ValueConverter<AccountName, string>(v => v.Value, v => new AccountName(v));

        // Account
        modelBuilder.Entity<Account>(b =>
        {
            b.HasKey(a => a.Id);

            b.Property(a => a.Name)
             .HasConversion(accountNameConverter)
             .IsRequired();

            b.Property(a => a.Type)
             .IsRequired();

            b.HasMany(a => a.Holdings)
             .WithOne(h => h.Account)
             .HasForeignKey(h => h.AccountId);
        });

        // Holding
        modelBuilder.Entity<Holding>(b =>
        {
            b.HasKey(h => h.Id);

            b.Property(h => h.Symbol)
             .HasConversion(symbolConverter)
             .IsRequired();

            b.Property(h => h.Quantity)
             .HasConversion(quantityConverter)
             .IsRequired();

            b.Property(h => h.AccountId)
             .IsRequired();
        });
    }
}