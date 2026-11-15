// ARCHITECTURAL INTENT: EF Core configuration for TermLoanPartSettlementRecord entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clause 4.2.17.

using CBS.Domain.Enums;
using CBS.Domain.Lending.Term;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class TermLoanPartSettlementRecordConfiguration : IEntityTypeConfiguration<TermLoanPartSettlementRecord>
{
    public void Configure(EntityTypeBuilder<TermLoanPartSettlementRecord> builder)
    {
        builder.ToTable("term_loan_part_settlement_records");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").IsRequired();

        builder.Property(p => p.LoanAccountNumber)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasColumnName("loan_account_number")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(p => p.SettlementDate).HasColumnName("settlement_date").IsRequired();

        builder.Property(p => p.PrepaymentAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("prepayment_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.PrepaymentFee)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("prepayment_fee_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.Strategy)
            .HasConversion<string>()
            .HasColumnName("strategy")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(p => p.PreviousEmi)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("previous_emi_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.NewEmi)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("new_emi_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.PreviousRemainingTenor).HasColumnName("previous_remaining_tenor").IsRequired();
        builder.Property(p => p.NewRemainingTenor).HasColumnName("new_remaining_tenor").IsRequired();
        builder.Property(p => p.PreviousMaturityDate).HasColumnName("previous_maturity_date").IsRequired();
        builder.Property(p => p.NewMaturityDate).HasColumnName("new_maturity_date").IsRequired();
        builder.Property(p => p.ProcessedByUserId).HasColumnName("processed_by_user_id").HasMaxLength(64).IsRequired();
        builder.Property(p => p.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(p => p.LoanAccountNumber);
        builder.HasIndex(p => p.SettlementDate);
    }
}
