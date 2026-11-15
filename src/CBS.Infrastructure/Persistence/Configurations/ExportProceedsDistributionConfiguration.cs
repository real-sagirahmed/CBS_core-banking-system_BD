using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class ExportProceedsDistributionConfiguration : IEntityTypeConfiguration<ExportProceedsDistributionRecord>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public void Configure(EntityTypeBuilder<ExportProceedsDistributionRecord> builder)
    {
        builder.ToTable("trade_export_proceeds_distributions");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.RealizationReference)
            .HasColumnName("realization_reference")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(d => d.NostroReference)
            .HasColumnName("nostro_reference")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(d => d.BillNumber)
            .HasColumnName("bill_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(d => d.ExpNumber)
            .HasColumnName("exp_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.MasterLcNumber)
            .HasColumnName("master_lc_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.PrcNumber)
            .HasColumnName("prc_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(d => d.GrossProceedsFc)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("gross_proceeds_fc_json")
            .IsRequired();

        builder.Property(d => d.ExchangeRate)
            .HasColumnName("exchange_rate")
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(d => d.GrossProceedsBdt)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("gross_proceeds_bdt_json")
            .IsRequired();

        builder.Property(d => d.Tier1_ForeignAgentCommissionBdt)
            .HasColumnName("tier1_foreign_agent_commission_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.Tier2_LocalAgentCommissionBdt)
            .HasColumnName("tier2_local_agent_commission_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.Tier3_BtbSundryRetentionBdt)
            .HasColumnName("tier3_btb_sundry_retention_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.Tier4_LoanLiquidationBdt)
            .HasColumnName("tier4_loan_liquidation_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.Tier5_AitTaxDeductedBdt)
            .HasColumnName("tier5_ait_tax_deducted_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.Tier6_ErqRetentionFc)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("tier6_erq_retention_fc_json")
            .IsRequired();

        builder.Property(d => d.Tier6_ErqRetentionBdt)
            .HasColumnName("tier6_erq_retention_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.Tier7_NetCreditedCasaBdt)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("tier7_net_credited_casa_bdt_json")
            .IsRequired();

        builder.Property(d => d.ExporterAccountNumber)
            .HasColumnName("exporter_account_number")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(d => d.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(d => d.ExecutedByUserId)
            .HasColumnName("executed_by_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.ExecutedAtUtc)
            .HasColumnName("executed_at_utc")
            .IsRequired();

        builder.HasIndex(d => d.RealizationReference).HasDatabaseName("ix_trade_dist_ref");
        builder.HasIndex(d => d.BillNumber).HasDatabaseName("ix_trade_dist_bill");
        builder.HasIndex(d => d.PrcNumber).HasDatabaseName("ix_trade_dist_prc");
    }
}
