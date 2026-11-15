// ARCHITECTURAL INTENT: EF Core configuration for QuardLoanFacility aggregate
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.3 (Clauses 4.3.1 - 4.3.13)
// and Central Bank Guidelines for Islamic Banking.

using CBS.Domain.Enums;
using CBS.Domain.Lending.Quard;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class QuardLoanFacilityConfiguration : IEntityTypeConfiguration<QuardLoanFacility>
{
    public void Configure(EntityTypeBuilder<QuardLoanFacility> builder)
    {
        builder.ToTable("quard_loan_facilities");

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

        builder.Property(f => f.QuardType)
            .HasConversion<string>()
            .HasColumnName("quard_type")
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(f => f.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(32)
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

        builder.Property(f => f.InterestRate)
            .HasColumnName("interest_rate")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(f => f.ProfitRate)
            .HasColumnName("profit_rate")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(f => f.ActualAdministrativeFee)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("actual_administrative_fee_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.PaidAdministrativeFee)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("paid_administrative_fee_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.AccruedTaWidhCharity)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("accrued_tawidh_charity_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.PaidTaWidhCharity)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("paid_tawidh_charity_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.TenureMonths)
            .HasColumnName("tenure_months")
            .IsRequired();

        builder.Property(f => f.RemainingTenorMonths)
            .HasColumnName("remaining_tenor_months")
            .IsRequired();

        builder.Property(f => f.MonthlyInstallmentAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("monthly_installment_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.SanctionDate).HasColumnName("sanction_date").IsRequired();
        builder.Property(f => f.MaturityDate).HasColumnName("maturity_date").IsRequired();
        builder.Property(f => f.FirstInstallmentDate).HasColumnName("first_installment_date").IsRequired();

        builder.Property(f => f.RepaymentSourceAccountNumber)
            .HasColumnName("repayment_source_account")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(f => f.PurposeCode)
            .HasColumnName("purpose_code")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(f => f.MisSectorCode)
            .HasColumnName("mis_sector_code")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(f => f.DaysPastDue)
            .HasColumnName("days_past_due")
            .IsRequired();

        builder.Property(f => f.ClassificationStatus)
            .HasConversion<string>()
            .HasColumnName("classification_status")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(f => f.RequiredProvisionAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("required_provision_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(f => f.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(f => f.ClosedAtUtc).HasColumnName("closed_at_utc");

        // Owned Value Object: Collateral Security
        builder.OwnsOne(f => f.CollateralSecurity, cb =>
        {
            cb.Property(c => c.QuardType).HasConversion<string>().HasColumnName("collateral_quard_type").HasMaxLength(16);
            cb.Property(c => c.LienDepositAccountNumber).HasColumnName("lien_deposit_account").HasMaxLength(32);
            cb.Property(c => c.LienDepositAmount).HasColumnName("lien_deposit_amount").HasPrecision(18, 2);
            cb.Property(c => c.LienDepositMaturityDate).HasColumnName("lien_deposit_maturity_date");
            cb.Property(c => c.LienMarginPercentage).HasColumnName("lien_margin_percentage").HasPrecision(5, 2);

            cb.Property(c => c.PropertyAddress).HasColumnName("property_address").HasMaxLength(256);
            cb.Property(c => c.MarketValue).HasColumnName("property_market_value").HasPrecision(18, 2);
            cb.Property(c => c.ForcedSaleValue).HasColumnName("property_forced_sale_value").HasPrecision(18, 2);
            cb.Property(c => c.ValuationDate).HasColumnName("property_valuation_date");
            cb.Property(c => c.SurveyorFirmName).HasColumnName("property_surveyor_firm").HasMaxLength(128);
            cb.Property(c => c.DeedNumber).HasColumnName("property_deed_number").HasMaxLength(64);
            cb.Property(c => c.KhatianNumber).HasColumnName("property_khatian_number").HasMaxLength(64);

            cb.Property(c => c.EmployerOrganizationName).HasColumnName("pf_employer_name").HasMaxLength(128);
            cb.Property(c => c.ProvidentFundMembershipNumber).HasColumnName("pf_membership_number").HasMaxLength(64);
            cb.Property(c => c.VestedPfBalance).HasColumnName("pf_vested_balance").HasPrecision(18, 2);
            cb.Property(c => c.PfLienConfirmationRef).HasColumnName("pf_lien_confirmation_ref").HasMaxLength(64);

            cb.Property(c => c.BenevolentFundName).HasColumnName("bf_fund_name").HasMaxLength(128);
            cb.Property(c => c.BenevolentMembershipNumber).HasColumnName("bf_membership_number").HasMaxLength(64);
            cb.Property(c => c.EntitledBenefitAmount).HasColumnName("bf_entitled_benefit_amount").HasPrecision(18, 2);

            cb.Property(c => c.LinkedAlWadiahAccountNumber).HasColumnName("qaca_linked_account").HasMaxLength(32);
            cb.Property(c => c.OverdraftLimit).HasColumnName("qaca_overdraft_limit").HasPrecision(18, 2);
        });

        // Child Collections
        builder.HasMany(f => f.Tranches)
            .WithOne()
            .HasForeignKey(t => t.LoanAccountNumber)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(f => f.ScheduleItems)
            .WithOne()
            .HasForeignKey(s => s.LoanAccountNumber)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(f => f.PartSettlementRecords)
            .WithOne()
            .HasForeignKey(p => p.LoanAccountNumber)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(f => f.Cif);
        builder.HasIndex(f => f.BranchCode);
        builder.HasIndex(f => f.QuardType);
        builder.HasIndex(f => f.Status);
        builder.HasIndex(f => f.ClassificationStatus);
        builder.HasIndex(f => f.MaturityDate);
    }
}
