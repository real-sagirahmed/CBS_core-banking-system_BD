// ARCHITECTURAL INTENT: EF Core configuration for FixedTermLoanFacility aggregate
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.2.

using CBS.Domain.Enums;
using CBS.Domain.Lending.Term;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class FixedTermLoanFacilityConfiguration : IEntityTypeConfiguration<FixedTermLoanFacility>
{
    public void Configure(EntityTypeBuilder<FixedTermLoanFacility> builder)
    {
        builder.ToTable("fixed_term_loan_facilities");

        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasColumnName("account_number")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(f => f.Cif)
            .HasConversion(v => v.Value, v => new CifNumber(v))
            .HasColumnName("cif_number")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(f => f.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(f => f.PurposeCode)
            .HasColumnName("purpose_code")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(f => f.SanctionLimit)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("sanction_limit_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.DisbursedAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("disbursed_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.OutstandingPrincipal)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("outstanding_principal_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.RegularAccruedInterest)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("regular_accrued_interest_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.OverdueInterest)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("overdue_interest_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.PenalInterest)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("penal_interest_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.AccruedCharges)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("accrued_charges_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.InterestSuspense)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("interest_suspense_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.AnnualInterestRate)
            .HasColumnName("annual_interest_rate")
            .HasPrecision(8, 4)
            .IsRequired();

        builder.Property(f => f.MinInterestRate)
            .HasColumnName("min_interest_rate")
            .HasPrecision(8, 4)
            .IsRequired();

        builder.Property(f => f.MaxInterestRate)
            .HasColumnName("max_interest_rate")
            .HasPrecision(8, 4)
            .IsRequired();

        builder.Property(f => f.PenalInterestRate)
            .HasColumnName("penal_interest_rate")
            .HasPrecision(8, 4)
            .IsRequired();

        builder.Property(f => f.TenureMonths).HasColumnName("tenure_months").IsRequired();
        builder.Property(f => f.MoratoriumMonths).HasColumnName("moratorium_months").IsRequired();

        builder.Property(f => f.MoratoriumTreatment)
            .HasConversion<string>()
            .HasColumnName("moratorium_treatment")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(f => f.AmortizationType)
            .HasConversion<string>()
            .HasColumnName("amortization_type")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(f => f.BalloonAmount)
            .HasColumnName("balloon_amount_bdt")
            .HasPrecision(18, 2);

        builder.Property(f => f.SanctionAdviceReference)
            .HasColumnName("sanction_advice_reference")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(f => f.SanctionDate).HasColumnName("sanction_date").IsRequired();
        builder.Property(f => f.FirstInstallmentDueDate).HasColumnName("first_installment_due_date").IsRequired();
        builder.Property(f => f.MaturityDate).HasColumnName("maturity_date").IsRequired();

        builder.Property(f => f.RepaymentCsaAccountNumber)
            .HasColumnName("repayment_casa_account_number")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(f => f.SanctionApprovedByUserId)
            .HasColumnName("sanction_approved_by_user_id")
            .HasMaxLength(64);

        builder.Property(f => f.BorrowerAcceptanceDate).HasColumnName("borrower_acceptance_date");

        builder.Property(f => f.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(f => f.Classification)
            .HasConversion<string>()
            .HasColumnName("classification")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(f => f.DaysPastDue).HasColumnName("days_past_due").IsRequired();

        builder.Property(f => f.EligibleCollateralFsv)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("eligible_collateral_fsv_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        // Foreign key to CAD Checklist
        builder.HasOne(f => f.CadChecklist)
            .WithOne()
            .HasForeignKey<CadDisbursementChecklist>(c => c.LoanAccountNumber)
            .OnDelete(DeleteBehavior.Cascade);

        // Child navigations
        builder.HasMany(f => f.ScheduleItems)
            .WithOne()
            .HasForeignKey(s => s.LoanAccountNumber)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(f => f.Tranches)
            .WithOne()
            .HasForeignKey(t => t.LoanAccountNumber)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(f => f.PartSettlementRecords)
            .WithOne()
            .HasForeignKey(p => p.LoanAccountNumber)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(f => f.RepricingRecords)
            .WithOne()
            .HasForeignKey(r => r.LoanAccountNumber)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(f => f.Cif);
        builder.HasIndex(f => f.BranchCode);
        builder.HasIndex(f => f.Status);
        builder.HasIndex(f => f.Classification);
        builder.HasIndex(f => f.MaturityDate);
    }
}
