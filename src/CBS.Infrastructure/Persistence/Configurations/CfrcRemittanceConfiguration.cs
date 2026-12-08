using System.Text.Json;
using CBS.Domain.ForeignRemittance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

// ARCHITECTURAL INTENT:
// EF Core Configuration for Module 5.3 CFRC Remittance Aggregate Root
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.3.1 - 5.3.5.
public class CfrcRemittanceConfiguration : IEntityTypeConfiguration<CfrcRemittanceTransaction>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public void Configure(EntityTypeBuilder<CfrcRemittanceTransaction> builder)
    {
        builder.ToTable("cfrc_remittance_transactions");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasColumnName("reference_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(r => r.Direction)
            .HasConversion<string>()
            .HasColumnName("direction")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(r => r.Channel)
            .HasConversion<string>()
            .HasColumnName("channel")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(r => r.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(r => r.PurposeType)
            .HasConversion<string>()
            .HasColumnName("purpose_type")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(r => r.RemittanceAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("remittance_amount_json")
            .IsRequired();

        builder.Property(r => r.ExchangeRate)
            .HasColumnName("exchange_rate")
            .HasPrecision(18, 6)
            .IsRequired();

        builder.Property(r => r.EquivalentBdtAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("equivalent_bdt_amount_json")
            .IsRequired();

        builder.Property(r => r.GovernmentIncentiveAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("government_incentive_amount_json")
            .IsRequired();

        builder.Property(r => r.SenderName)
            .HasColumnName("sender_name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(r => r.SenderCountry)
            .HasColumnName("sender_country")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(r => r.SenderBicOrCode)
            .HasColumnName("sender_bic_or_code")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(r => r.BeneficiaryName)
            .HasColumnName("beneficiary_name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(r => r.BeneficiaryAccountNumber)
            .HasColumnName("beneficiary_account_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(r => r.BeneficiaryRoutingNumber)
            .HasColumnName("beneficiary_routing_number")
            .HasMaxLength(32);

        builder.Property(r => r.BeneficiaryBankName)
            .HasColumnName("beneficiary_bank_name")
            .HasMaxLength(150);

        builder.Property(r => r.LinkedLcNumber)
            .HasColumnName("linked_lc_number")
            .HasMaxLength(64);

        builder.Property(r => r.LinkedExpNumber)
            .HasColumnName("linked_exp_number")
            .HasMaxLength(64);

        builder.Property(r => r.SwiftMt103Text)
            .HasColumnName("swift_mt103_text")
            .HasMaxLength(4000);

        builder.Property(r => r.TestKeyUsed)
            .HasColumnName("test_key_used")
            .HasMaxLength(64);

        builder.Property(r => r.IsTestKeyVerified)
            .HasColumnName("is_test_key_verified")
            .IsRequired();

        builder.Property(r => r.SanctionScreeningPassed)
            .HasColumnName("sanction_screening_passed")
            .IsRequired();

        builder.Property(r => r.SanctionScreenedAtUtc)
            .HasColumnName("sanction_screened_at_utc");

        builder.Property(r => r.SanctionRemarks)
            .HasColumnName("sanction_remarks")
            .HasMaxLength(500);

        builder.Property(r => r.CfrcMakerUserId)
            .HasColumnName("cfrc_maker_user_id")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(r => r.CfrcCheckerUserId)
            .HasColumnName("cfrc_checker_user_id")
            .HasMaxLength(64);

        builder.Property(r => r.ApprovedAtUtc)
            .HasColumnName("approved_at_utc");

        builder.Property(r => r.NostroAccountCode)
            .HasColumnName("nostro_account_code")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(r => r.DisbursedVoucherNumber)
            .HasColumnName("disbursed_voucher_number")
            .HasMaxLength(64);

        builder.Property(r => r.SettledAtUtc)
            .HasColumnName("settled_at_utc");

        builder.Property(r => r.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(16)
            .IsRequired();

        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.Direction);
        builder.HasIndex(r => r.Channel);
        builder.HasIndex(r => r.NostroAccountCode);
    }
}
