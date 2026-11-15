// ARCHITECTURAL INTENT: EF Core configuration for RepaymentScheduleItem entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clauses 4.2.4, 4.2.11, 4.2.16.

using CBS.Domain.Enums;
using CBS.Domain.Lending.Term;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class RepaymentScheduleItemConfiguration : IEntityTypeConfiguration<RepaymentScheduleItem>
{
    public void Configure(EntityTypeBuilder<RepaymentScheduleItem> builder)
    {
        builder.ToTable("term_loan_repayment_schedules");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").IsRequired();

        builder.Property(s => s.LoanAccountNumber)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasColumnName("loan_account_number")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(s => s.InstallmentNumber).HasColumnName("installment_number").IsRequired();
        builder.Property(s => s.DueDate).HasColumnName("due_date").IsRequired();

        builder.Property(s => s.OpeningPrincipal)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("opening_principal_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.PrincipalDue)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("principal_due_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.InterestDue)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("interest_due_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.TotalInstallmentDue)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("total_installment_due_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.ClosingPrincipal)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("closing_principal_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.PaidPrincipal)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("paid_principal_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.PaidInterest)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("paid_interest_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(s => s.PaidAtUtc).HasColumnName("paid_at_utc");

        builder.HasIndex(s => new { s.LoanAccountNumber, s.InstallmentNumber }).IsUnique();
        builder.HasIndex(s => s.DueDate);
        builder.HasIndex(s => s.Status);
    }
}
