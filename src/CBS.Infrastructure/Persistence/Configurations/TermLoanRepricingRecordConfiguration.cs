// ARCHITECTURAL INTENT: EF Core configuration for TermLoanRepricingRecord entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clauses 4.2.25, 4.2.29.

using CBS.Domain.Lending.Term;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class TermLoanRepricingRecordConfiguration : IEntityTypeConfiguration<TermLoanRepricingRecord>
{
    public void Configure(EntityTypeBuilder<TermLoanRepricingRecord> builder)
    {
        builder.ToTable("term_loan_repricing_records");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id").IsRequired();

        builder.Property(r => r.LoanAccountNumber)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasColumnName("loan_account_number")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(r => r.EffectiveDate).HasColumnName("effective_date").IsRequired();
        builder.Property(r => r.OldInterestRate).HasColumnName("old_interest_rate").HasPrecision(8, 4).IsRequired();
        builder.Property(r => r.NewInterestRate).HasColumnName("new_interest_rate").HasPrecision(8, 4).IsRequired();
        builder.Property(r => r.BenchmarkSpreadReference).HasColumnName("benchmark_spread_reference").HasMaxLength(128);
        builder.Property(r => r.ApprovedByUserId).HasColumnName("approved_by_user_id").HasMaxLength(64).IsRequired();
        builder.Property(r => r.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(r => r.LoanAccountNumber);
        builder.HasIndex(r => r.EffectiveDate);
    }
}
