using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Treasury.Domain.AggregateModels.AccountAggregate;

namespace Treasury.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(account => account.Id);

        builder.ComplexProperty(account => account.Balance, MoneyMapping.Configure);

        builder.Property(account => account.Status)
            .HasConversion<string>();
    }
}
