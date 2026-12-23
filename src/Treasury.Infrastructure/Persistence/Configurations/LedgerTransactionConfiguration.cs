using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Treasury.Domain.AggregateModels.AccountAggregate;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

namespace Treasury.Infrastructure.Persistence.Configurations;

public class LedgerTransactionConfiguration : IEntityTypeConfiguration<LedgerTransaction>
{
    public void Configure(EntityTypeBuilder<LedgerTransaction> builder)
    {
        builder.ToTable("LedgerTransactions");

        builder.HasKey(transaction => transaction.Id);

        // Whatever the code does, the database never accepts the same operationId twice.
        builder.HasIndex(transaction => transaction.OperationId)
            .IsUnique();

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(transaction => transaction.SourceAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(transaction => transaction.TargetAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ComplexProperty(transaction => transaction.AmountDebited, MoneyMapping.Configure);
        builder.ComplexProperty(transaction => transaction.AmountCredited, MoneyMapping.Configure);

        // EF only maps by itself the properties that can be written, and these cannot.
        builder.Property(transaction => transaction.OperationId);
        builder.Property(transaction => transaction.Fx);
        builder.Property(transaction => transaction.CreatedAt);
        builder.Property(transaction => transaction.Status)
            .HasConversion<string>();
    }
}
