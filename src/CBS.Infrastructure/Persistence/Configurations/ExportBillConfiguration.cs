using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class ExportBillConfiguration : IEntityTypeConfiguration<ExportBill>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public void Configure(EntityTypeBuilder<ExportBill> builder)
    {
        builder.ToTable("trade_export_bills");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasColumnName("bill_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.BillType)
            .HasConversion<string>()
            .HasColumnName("bill_type")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.MasterLcNumber)
            .HasColumnName("master_lc_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.JobNumber)
            .HasColumnName("job_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.ExpNumber)
            .HasColumnName("exp_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.ExporterCustomerId)
            .HasColumnName("exporter_customer_id")
            .IsRequired();

        builder.Property(b => b.ExporterCif)
            .HasColumnName("exporter_cif")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.BillAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("bill_amount_json")
            .IsRequired();

        builder.Property(b => b.PurchaseAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("purchase_amount_json")
            .IsRequired();

        builder.Property(b => b.MarginHeld)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("margin_held_json")
            .IsRequired();

        builder.Property(b => b.ShippedOnBoardDate)
            .HasColumnName("shipped_on_board_date")
            .IsRequired();

        builder.Property(b => b.InvoiceNumber)
            .HasColumnName("invoice_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.InvoiceDate)
            .HasColumnName("invoice_date")
            .IsRequired();

        builder.Property(b => b.AirwayOrBlNumber)
            .HasColumnName("airway_or_bl_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.CarrierName)
            .HasColumnName("carrier_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.VesselName)
            .HasColumnName("vessel_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.DocumentsCount)
            .HasColumnName("documents_count")
            .IsRequired();

        builder.Property(b => b.TenorDays)
            .HasColumnName("tenor_days")
            .IsRequired();

        builder.Property(b => b.MaturityDate)
            .HasColumnName("maturity_date")
            .IsRequired();

        builder.Property(b => b.DraweeBankBic)
            .HasColumnName("drawee_bank_bic")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.DraweeBankName)
            .HasColumnName("drawee_bank_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.RealizedAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("realized_amount_json")
            .IsRequired();

        builder.Property(b => b.RealizedAtUtc)
            .HasColumnName("realized_at_utc");

        builder.Property(b => b.AcceptedAtUtc)
            .HasColumnName("accepted_at_utc");

        builder.Property(b => b.DiscountedAtUtc)
            .HasColumnName("discounted_at_utc");

        builder.Property(b => b.DiscountRateAnnual)
            .HasColumnName("discount_rate_annual")
            .HasPrecision(5, 2);

        builder.Property(b => b.ForcedLoanAccountNumber)
            .HasColumnName("forced_loan_account_number")
            .HasMaxLength(20);

        builder.Property(b => b.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(b => b.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.LodgedAtUtc)
            .HasColumnName("lodged_at_utc")
            .IsRequired();

        builder.Ignore(b => b.DomainEvents);

        builder.HasIndex(b => b.MasterLcNumber).HasDatabaseName("ix_trade_exp_bill_master_lc");
        builder.HasIndex(b => b.JobNumber).HasDatabaseName("ix_trade_exp_bill_job");
        builder.HasIndex(b => b.ExpNumber).HasDatabaseName("ix_trade_exp_bill_exp");
        builder.HasIndex(b => b.Status).HasDatabaseName("ix_trade_exp_bill_status");
    }
}
