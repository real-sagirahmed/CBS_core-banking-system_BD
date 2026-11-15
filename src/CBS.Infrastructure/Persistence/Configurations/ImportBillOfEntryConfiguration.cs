using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class ImportBillOfEntryConfiguration : IEntityTypeConfiguration<ImportBillOfEntry>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public void Configure(EntityTypeBuilder<ImportBillOfEntry> builder)
    {
        builder.ToTable("trade_customs_bills_of_entry");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("bill_of_entry_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(e => e.CustomsOfficeCode)
            .HasColumnName("customs_office_code")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.CustomsOfficeName)
            .HasColumnName("customs_office_name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.BillOfEntryDate)
            .HasColumnName("bill_of_entry_date")
            .IsRequired();

        builder.Property(e => e.LcNumber)
            .HasColumnName("lc_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(e => e.BillNumber)
            .HasColumnName("bill_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(e => e.HsCode)
            .HasConversion(v => v.Code, v => HsCode.Create(v, false, false))
            .HasColumnName("hs_code")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.ItemDescription)
            .HasColumnName("item_description")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.DeclaredQuantity)
            .HasColumnName("declared_quantity")
            .HasPrecision(18, 4);

        builder.Property(e => e.DeclaredValue)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("declared_value_json")
            .IsRequired();

        builder.Property(e => e.CrfValue)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("crf_value_json")
            .IsRequired();

        builder.Property(e => e.CommercialInvoiceValue)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("commercial_invoice_value_json")
            .IsRequired();

        builder.Property(e => e.DeviationPercentage)
            .HasColumnName("deviation_percentage")
            .HasPrecision(5, 2);

        builder.Property(e => e.IsReportedToCentralBank)
            .HasColumnName("is_reported_to_central_bank")
            .IsRequired();

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.VerifiedByUserId)
            .HasColumnName("verified_by_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.VerifiedAtUtc)
            .HasColumnName("verified_at_utc")
            .IsRequired();

        builder.Property(e => e.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Ignore(e => e.DomainEvents);

        builder.HasIndex(e => e.LcNumber).HasDatabaseName("ix_trade_boe_lc");
        builder.HasIndex(e => e.BillNumber).HasDatabaseName("ix_trade_boe_bill");
    }
}
