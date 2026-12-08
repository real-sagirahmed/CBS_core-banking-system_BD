using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

// ARCHITECTURAL INTENT:
// EF Core Configuration for Module 5.4 Enterprise Bank Guarantee Aggregate Root and child records
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.0 and 5.4.1-i through 5.4.1-xiv.
public class BankGuaranteeConfiguration : IEntityTypeConfiguration<BankGuarantee>
{
    public void Configure(EntityTypeBuilder<BankGuarantee> builder)
    {
        builder.ToTable("bank_guarantees");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasColumnName("bank_guarantee_id")
            .ValueGeneratedNever()
            .IsRequired();

        builder.Property(b => b.BgNumber)
            .HasColumnName("bg_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.Type)
            .HasConversion<string>()
            .HasColumnName("guarantee_type")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.ApplicantCif)
            .HasConversion(v => v.Value, v => new CifNumber(v))
            .HasColumnName("applicant_cif")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.ApplicantName)
            .HasColumnName("applicant_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(b => b.ApplicantDomicile)
            .HasConversion<string>()
            .HasColumnName("applicant_domicile")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.ApplicantCountry)
            .HasColumnName("applicant_country")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.CounterGuaranteeReference)
            .HasColumnName("counter_guarantee_ref")
            .HasMaxLength(100);

        builder.Property(b => b.CounterGuaranteeIssuingBankBic)
            .HasColumnName("counter_guarantee_bic")
            .HasMaxLength(20);

        builder.Property(b => b.CounterGuaranteeExpiryDate)
            .HasColumnName("counter_guarantee_expiry_date");

        builder.Property(b => b.BeneficiaryName)
            .HasColumnName("beneficiary_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(b => b.BeneficiaryAddress)
            .HasColumnName("beneficiary_address")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(b => b.BeneficiaryDomicile)
            .HasConversion<string>()
            .HasColumnName("beneficiary_domicile")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.BeneficiaryCountry)
            .HasColumnName("beneficiary_country")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.AdvisingBankBic)
            .HasColumnName("advising_bank_bic")
            .HasMaxLength(20);

        builder.Property(b => b.SwiftMt760Text)
            .HasColumnName("swift_mt760_text")
            .HasMaxLength(4000);

        builder.Property(b => b.IssuingBranchCode)
            .HasColumnName("issuing_branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(b => b.CurrencyCode)
            .HasColumnName("currency_code")
            .HasMaxLength(8)
            .IsRequired();

        builder.Property(b => b.ExchangeRate)
            .HasColumnName("exchange_rate")
            .HasPrecision(18, 6)
            .IsRequired();

        builder.Property(b => b.GuaranteeAmount)
            .HasConversion(
                v => v.Amount,
                v => Money.Bdt(v))
            .HasColumnName("guarantee_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.EquivalentBdtAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("equivalent_bdt_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.OutstandingGuaranteeAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("outstanding_guarantee_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.EncashedAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("encashed_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.CashMarginAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("cash_margin_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.OperativeAccountNumber)
            .HasColumnName("operative_account_number")
            .HasMaxLength(32);

        builder.Property(b => b.CollateralDepositAccountNumber)
            .HasColumnName("collateral_deposit_account")
            .HasMaxLength(32);

        builder.Property(b => b.CollateralDepositType)
            .HasColumnName("collateral_deposit_type")
            .HasMaxLength(10);

        builder.Property(b => b.CollateralLienAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("collateral_lien_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.ActiveDepositLienId)
            .HasColumnName("active_deposit_lien_id")
            .HasMaxLength(64);

        builder.Property(b => b.MarginPercentage)
            .HasColumnName("margin_percentage")
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(b => b.CommissionSettlementSource)
            .HasConversion<string>()
            .HasColumnName("commission_settlement_source")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(b => b.CommissionNostroAccountCode)
            .HasColumnName("commission_nostro_account_code")
            .HasMaxLength(64);

        builder.Property(b => b.CommissionRealizationMode)
            .HasConversion<string>()
            .HasColumnName("commission_realization_mode")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(b => b.CommissionRatePerQuarter)
            .HasColumnName("commission_rate_per_quarter")
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(b => b.CommissionAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("commission_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.VatAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("vat_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.TotalFeePayable)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("total_fee_payable_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.RecognizedCommissionAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("recognized_commission_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.DeferredCommissionAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("deferred_commission_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.IssueDate)
            .HasColumnName("issue_date")
            .IsRequired();

        builder.Property(b => b.EffectiveDate)
            .HasColumnName("effective_date")
            .IsRequired();

        builder.Property(b => b.ExpiryDate)
            .HasColumnName("expiry_date")
            .IsRequired();

        builder.Property(b => b.ClaimPeriodDays)
            .HasColumnName("claim_period_days")
            .IsRequired();

        builder.Property(b => b.ExpiryType)
            .HasConversion<string>()
            .HasColumnName("expiry_type")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(b => b.SanctionScreeningPassed)
            .HasColumnName("sanction_screening_passed")
            .IsRequired();

        builder.Property(b => b.SanctionScreenedBy)
            .HasColumnName("sanction_screened_by")
            .HasMaxLength(50);

        builder.Property(b => b.SanctionScreenedAtUtc)
            .HasColumnName("sanction_screened_at_utc");

        builder.Property(b => b.SanctionRemarks)
            .HasColumnName("sanction_remarks")
            .HasMaxLength(500);

        builder.Property(b => b.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.CheckerUserId)
            .HasColumnName("checker_user_id")
            .HasMaxLength(50);

        builder.Property(b => b.AuthorizedAtUtc)
            .HasColumnName("authorized_at_utc");

        builder.Property(b => b.MisSectorCode)
            .HasColumnName("mis_sector_code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.MisPurposeCode)
            .HasColumnName("mis_purpose_code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.UserDefinedFieldsJson)
            .HasColumnName("user_defined_fields_json")
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(b => b.LastAmendmentMode)
            .HasConversion<string>()
            .HasColumnName("last_amendment_mode")
            .HasMaxLength(30);

        builder.Property(b => b.AmendmentReference)
            .HasColumnName("amendment_ref")
            .HasMaxLength(100);

        builder.Property(b => b.ClaimLetterReference)
            .HasColumnName("claim_letter_ref")
            .HasMaxLength(100);

        builder.Property(b => b.ClaimDate)
            .HasColumnName("claim_date");

        builder.Property(b => b.ForcedLoanReference)
            .HasColumnName("forced_loan_ref")
            .HasMaxLength(64);

        builder.Property(b => b.CancellationMode)
            .HasConversion<string>()
            .HasColumnName("cancellation_mode")
            .HasMaxLength(30);

        builder.Property(b => b.ReleaseLetterReference)
            .HasColumnName("release_letter_ref")
            .HasMaxLength(100);

        builder.Property(b => b.OriginalReturned)
            .HasColumnName("original_returned")
            .IsRequired();

        builder.Property(b => b.CancelledDate)
            .HasColumnName("cancelled_date");

        builder.Property(b => b.IssuanceVoucherNumber)
            .HasColumnName("issuance_voucher_number")
            .HasMaxLength(64);

        builder.Property(b => b.LastLifecycleVoucherNumber)
            .HasColumnName("last_lifecycle_voucher_number")
            .HasMaxLength(64);

        builder.HasMany(b => b.Amendments)
            .WithOne()
            .HasForeignKey(a => a.BankGuaranteeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(b => b.Amendments)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(b => b.CommissionAccrualSchedule)
            .WithOne()
            .HasForeignKey(c => c.BankGuaranteeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(b => b.CommissionAccrualSchedule)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(b => b.MarginLedgerEntries)
            .WithOne()
            .HasForeignKey(m => m.BankGuaranteeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(b => b.MarginLedgerEntries)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(b => b.BgNumber).IsUnique();
        builder.HasIndex(b => b.IssuingBranchCode);
        builder.HasIndex(b => b.Status);
    }
}

public class BankGuaranteeAmendmentRecordConfiguration : IEntityTypeConfiguration<BankGuaranteeAmendmentRecord>
{
    public void Configure(EntityTypeBuilder<BankGuaranteeAmendmentRecord> builder)
    {
        builder.ToTable("bank_guarantee_amendments");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("amendment_id")
            .ValueGeneratedNever();

        builder.Property(a => a.BankGuaranteeId)
            .HasColumnName("bank_guarantee_id")
            .IsRequired();

        builder.Property(a => a.AmendmentSequence)
            .HasColumnName("amendment_sequence")
            .IsRequired();

        builder.Property(a => a.DocumentMode)
            .HasConversion<string>()
            .HasColumnName("document_mode")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(a => a.PreviousAmountBdt)
            .HasColumnName("previous_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(a => a.NewAmountBdt)
            .HasColumnName("new_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(a => a.PreviousExpiryDate)
            .HasColumnName("previous_expiry_date")
            .IsRequired();

        builder.Property(a => a.NewExpiryDate)
            .HasColumnName("new_expiry_date")
            .IsRequired();

        builder.Property(a => a.AdditionalCommissionBdt)
            .HasColumnName("additional_commission_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(a => a.AdditionalVatBdt)
            .HasColumnName("additional_vat_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(a => a.ApprovalReference)
            .HasColumnName("approval_ref")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.DischargeMemoReference)
            .HasColumnName("discharge_memo_ref")
            .HasMaxLength(100);

        builder.Property(a => a.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.CheckerUserId)
            .HasColumnName("checker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.VoucherNumber)
            .HasColumnName("voucher_number")
            .HasMaxLength(64);

        builder.Property(a => a.AmendedAtUtc)
            .HasColumnName("amended_at_utc")
            .IsRequired();

        builder.HasIndex(a => a.BankGuaranteeId);
    }
}

public class BankGuaranteeCommissionAccrualItemConfiguration : IEntityTypeConfiguration<BankGuaranteeCommissionAccrualItem>
{
    public void Configure(EntityTypeBuilder<BankGuaranteeCommissionAccrualItem> builder)
    {
        builder.ToTable("bank_guarantee_commission_accruals");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("accrual_item_id")
            .ValueGeneratedNever();

        builder.Property(c => c.BankGuaranteeId)
            .HasColumnName("bank_guarantee_id")
            .IsRequired();

        builder.Property(c => c.PeriodNumber)
            .HasColumnName("period_number")
            .IsRequired();

        builder.Property(c => c.AccrualDueDate)
            .HasColumnName("accrual_due_date")
            .IsRequired();

        builder.Property(c => c.AccrualAmountBdt)
            .HasColumnName("accrual_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(c => c.IsRealized)
            .HasColumnName("is_realized")
            .IsRequired();

        builder.Property(c => c.RealizedAtUtc)
            .HasColumnName("realized_at_utc");

        builder.Property(c => c.RealizedByUserId)
            .HasColumnName("realized_by_user_id")
            .HasMaxLength(50);

        builder.Property(c => c.VoucherNumber)
            .HasColumnName("voucher_number")
            .HasMaxLength(64);

        builder.HasIndex(c => c.BankGuaranteeId);
        builder.HasIndex(c => c.AccrualDueDate);
    }
}

public class BankGuaranteeMarginLedgerEntryConfiguration : IEntityTypeConfiguration<BankGuaranteeMarginLedgerEntry>
{
    public void Configure(EntityTypeBuilder<BankGuaranteeMarginLedgerEntry> builder)
    {
        builder.ToTable("bank_guarantee_margin_entries");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .HasColumnName("margin_entry_id")
            .ValueGeneratedNever();

        builder.Property(m => m.BankGuaranteeId)
            .HasColumnName("bank_guarantee_id")
            .IsRequired();

        builder.Property(m => m.ActionType)
            .HasConversion<string>()
            .HasColumnName("action_type")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(m => m.AmountDeltaBdt)
            .HasColumnName("amount_delta_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(m => m.ResultingMarginBalanceBdt)
            .HasColumnName("resulting_margin_balance_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(m => m.VoucherNumber)
            .HasColumnName("voucher_number")
            .HasMaxLength(64);

        builder.Property(m => m.OfficerUserId)
            .HasColumnName("officer_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.Remarks)
            .HasColumnName("remarks")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(m => m.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(m => m.BankGuaranteeId);
    }
}
