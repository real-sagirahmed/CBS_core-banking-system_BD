using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class ProceedsRealizationCertificateConfiguration : IEntityTypeConfiguration<ProceedsRealizationCertificate>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public void Configure(EntityTypeBuilder<ProceedsRealizationCertificate> builder)
    {
        builder.ToTable("trade_proceeds_realization_certificates");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("prc_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(c => c.IssueDate)
            .HasColumnName("issue_date")
            .IsRequired();

        builder.Property(c => c.ExporterCif)
            .HasColumnName("exporter_cif")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.ExporterName)
            .HasColumnName("exporter_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.ErcNumber)
            .HasColumnName("erc_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.MasterLcNumber)
            .HasColumnName("master_lc_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.JobNumber)
            .HasColumnName("job_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.ExpNumber)
            .HasColumnName("exp_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.BillNumber)
            .HasColumnName("bill_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(c => c.RealizedForeignAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("realized_foreign_amount_json")
            .IsRequired();

        builder.Property(c => c.AppliedExchangeRate)
            .HasColumnName("applied_exchange_rate")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(c => c.EquivalentBdtAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("equivalent_bdt_amount_json")
            .IsRequired();

        builder.Property(c => c.ForeignAgentCommissionBdt)
            .HasColumnName("foreign_agent_commission_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(c => c.LocalAgentCommissionBdt)
            .HasColumnName("local_agent_commission_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(c => c.BtbSundryRetentionBdt)
            .HasColumnName("btb_sundry_retention_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(c => c.LoanLiquidationBdt)
            .HasColumnName("loan_liquidation_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(c => c.AitTaxDeductedBdt)
            .HasColumnName("ait_tax_deducted_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(c => c.NetCreditedToErqFcAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("net_credited_to_erq_fc_amount_json")
            .IsRequired();

        builder.Property(c => c.NetCreditedToCasaBdtAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("net_credited_to_casa_bdt_amount_json")
            .IsRequired();

        builder.Property(c => c.CashSubsidyEligibilityDeadline)
            .HasColumnName("cash_subsidy_eligibility_deadline")
            .IsRequired();

        builder.Property(c => c.IsCashSubsidyClaimed)
            .HasColumnName("is_cash_subsidy_claimed")
            .IsRequired();

        builder.Property(c => c.CashSubsidyClaimedAtUtc)
            .HasColumnName("cash_subsidy_claimed_at_utc");

        builder.Property(c => c.CashSubsidyClaimAmount)
            .HasColumnName("cash_subsidy_claim_amount")
            .HasPrecision(18, 2);

        builder.Property(c => c.TriplicateReportedToBangladeshBank)
            .HasColumnName("triplicate_reported_to_bangladesh_bank")
            .IsRequired();

        builder.Property(c => c.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(c => c.IssuerUserId)
            .HasColumnName("issuer_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Ignore(c => c.DomainEvents);

        builder.HasIndex(c => c.ExpNumber).HasDatabaseName("ix_trade_prc_exp");
        builder.HasIndex(c => c.BillNumber).HasDatabaseName("ix_trade_prc_bill");
        builder.HasIndex(c => c.MasterLcNumber).HasDatabaseName("ix_trade_prc_master_lc");
    }
}
