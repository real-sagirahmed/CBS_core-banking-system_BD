// ARCHITECTURAL INTENT: EF Core configuration for QuardRepaymentScheduleItem entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clause 4.3.3.

using CBS.Domain.Enums;
using CBS.Domain.Lending.Quard;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class QuardRepaymentScheduleItemConfiguration : IEntityTypeConfiguration<QuardRepaymentScheduleItem>
{
    public void Configure(EntityTypeBuilder<QuardRepaymentScheduleItem> builder)
    {
        builder.ToTable("quard_repayment_schedule_items");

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

        builder.Property(s => s.FeeDue)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("fee_due_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.PrincipalPaid)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("principal_paid_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.FeePaid)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("fee_paid_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.ClosingPrincipal)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("closing_principal_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(s => s.PaidDate).HasColumnName("paid_date");

        builder.HasIndex(s => new { s.LoanAccountNumber, s.InstallmentNumber }).IsUnique();
        builder.HasIndex(s => s.DueDate);
        builder.HasIndex(s => s.Status);
    }
}
