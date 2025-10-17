namespace InvestmentPortfolio.Infrastructure.Data.Configurations;

using InvestmentPortfolio.Domain.Entities;
using InvestmentPortfolio.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> b)
    {
        var accountNameConverter = new ValueConverter<AccountName, string>(v => v.Value, v => new AccountName(v));

        b.HasKey(a => a.Id);

        b.Property(a => a.Name)
         .HasConversion(accountNameConverter)
         .IsRequired();

        b.Property(a => a.Type).IsRequired();

        b.HasMany(a => a.Holdings)
         .WithOne(h => h.Account)
         .HasForeignKey(h => h.AccountId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}