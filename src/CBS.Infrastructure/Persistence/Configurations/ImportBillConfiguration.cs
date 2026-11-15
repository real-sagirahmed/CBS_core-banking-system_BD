using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class ImportBillConfiguration : IEntityTypeConfiguration<ImportBill>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public void Configure(EntityTypeBuilder<ImportBill> builder)
    {
        builder.ToTable("trade_import_bills");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasColumnName("bill_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.LcNumber)
            .HasColumnName("lc_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.DocumentReceivedSerial)
            .HasColumnName("doc_received_serial")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.AirwayBillOrBlNumber)
            .HasColumnName("bl_awb_number")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.CarrierName)
            .HasColumnName("carrier_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(b => b.VesselName)
            .HasColumnName("vessel_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(b => b.ShippedOnBoardDate)
            .HasColumnName("shipped_on_board_date")
            .IsRequired();

        builder.Property(b => b.InvoiceNumber)
            .HasColumnName("invoice_number")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.BillAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("bill_amount_json")
            .IsRequired();

        builder.Property(b => b.BillDate)
            .HasColumnName("bill_date")
            .IsRequired();

        builder.Property(b => b.MaturityDate)
            .HasColumnName("maturity_date")
            .IsRequired();

        builder.Property(b => b.PaymentTerm)
            .HasConversion<string>()
            .HasColumnName("payment_term")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(b => b.PresentingBankBic)
            .HasColumnName("presenting_bank_bic")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.LodgedAtUtc)
            .HasColumnName("lodged_at_utc")
            .IsRequired();

        builder.Property(b => b.Discrepancies)
            .HasColumnName("discrepancies")
            .HasMaxLength(2000);

        builder.Property(b => b.RefusalNoticeSentAtUtc)
            .HasColumnName("refusal_notice_sent_at_utc");

        builder.Property(b => b.RefusalMt734Message)
            .HasConversion(
                v => v == null ? null : JsonSerializer.Serialize(v, JsonOptions),
                v => v == null ? null : JsonSerializer.Deserialize<SwiftMt734Message>(v, JsonOptions))
            .HasColumnName("refusal_mt734_json");

        builder.Property(b => b.ApplicantWaiverReference)
            .HasColumnName("applicant_waiver_reference")
            .HasMaxLength(100);

        builder.Property(b => b.AcceptedAtUtc)
            .HasColumnName("accepted_at_utc");

        builder.Property(b => b.AcceptedByUserId)
            .HasColumnName("accepted_by_user_id")
            .HasMaxLength(50);

        builder.Property(b => b.ProportionateMarginReleased)
            .HasConversion(
                v => v == null ? null : JsonSerializer.Serialize(v, JsonOptions),
                v => v == null ? null : JsonSerializer.Deserialize<Money>(v, JsonOptions))
            .HasColumnName("proportionate_margin_released_json");

        builder.Property(b => b.RetiredAtUtc)
            .HasColumnName("retired_at_utc");

        builder.Property(b => b.RetiredByPaymentMethod)
            .HasColumnName("retired_by_payment_method")
            .HasMaxLength(150);

        builder.Property(b => b.TaggedPostImportLoanAccountNumber)
            .HasColumnName("tagged_post_import_loan_acc")
            .HasMaxLength(50);

        builder.Property(b => b.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.CheckerUserId)
            .HasColumnName("checker_user_id")
            .HasMaxLength(50);

        builder.Property(b => b.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Ignore(b => b.DomainEvents);

        builder.HasIndex(b => b.LcNumber).HasDatabaseName("ix_trade_bill_lc");
        builder.HasIndex(b => b.Status).HasDatabaseName("ix_trade_bill_status");
    }
}
