// ARCHITECTURAL INTENT: EF Core configuration for QuardTranche entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clause 4.3.2.

using CBS.Domain.Lending.Quard;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class QuardTrancheConfiguration : IEntityTypeConfiguration<QuardTranche>
{
    public void Configure(EntityTypeBuilder<QuardTranche> builder)
    {
        builder.ToTable("quard_tranches");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id").IsRequired();

        builder.Property(t => t.LoanAccountNumber)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasColumnName("loan_account_number")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(t => t.TrancheNumber).HasColumnName("tranche_number").IsRequired();

        builder.Property(t => t.Amount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(t => t.DisbursedDate).HasColumnName("disbursed_date").IsRequired();
        builder.Property(t => t.DisbursedByUserId).HasColumnName("disbursed_by_user_id").HasMaxLength(64).IsRequired();
        builder.Property(t => t.DisbursedToAccountNumber).HasColumnName("disbursed_to_account").HasMaxLength(32).IsRequired();
        builder.Property(t => t.Remarks).HasColumnName("remarks").HasMaxLength(255);
        builder.Property(t => t.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(t => new { t.LoanAccountNumber, t.TrancheNumber }).IsUnique();
        builder.HasIndex(t => t.DisbursedDate);
    }
}
