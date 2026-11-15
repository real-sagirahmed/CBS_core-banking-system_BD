using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class InwardDocumentaryCollectionConfiguration : IEntityTypeConfiguration<InwardDocumentaryCollection>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public void Configure(EntityTypeBuilder<InwardDocumentaryCollection> builder)
    {
        builder.ToTable("trade_inward_collections");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("collection_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(c => c.RemittingBankBic)
            .HasColumnName("remitting_bank_bic")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.RemittingBankReference)
            .HasColumnName("remitting_bank_reference")
            .HasMaxLength(100);

        builder.Property(c => c.DraweeCif)
            .HasColumnName("drawee_cif")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.DraweeName)
            .HasColumnName("drawee_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.DrawerName)
            .HasColumnName("drawer_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.DrawerCountry)
            .HasColumnName("drawer_country")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.CollectionType)
            .HasConversion<string>()
            .HasColumnName("collection_type")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.BillAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("bill_amount_json")
            .IsRequired();

        builder.Property(c => c.LodgedDate)
            .HasColumnName("lodged_date")
            .IsRequired();

        builder.Property(c => c.TenorDays)
            .HasColumnName("tenor_days")
            .IsRequired();

        builder.Property(c => c.MaturityDate)
            .HasColumnName("maturity_date")
            .IsRequired();

        builder.Property(c => c.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.AcceptedAtUtc)
            .HasColumnName("accepted_at_utc");

        builder.Property(c => c.AcceptedByUserId)
            .HasColumnName("accepted_by_user_id")
            .HasMaxLength(50);

        builder.Property(c => c.PaidAtUtc)
            .HasColumnName("paid_at_utc");

        builder.Property(c => c.PaymentReference)
            .HasColumnName("payment_reference")
            .HasMaxLength(100);

        builder.Property(c => c.ProtestReason)
            .HasColumnName("protest_reason")
            .HasMaxLength(500);

        builder.Property(c => c.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.CheckerUserId)
            .HasColumnName("checker_user_id")
            .HasMaxLength(50);

        builder.Property(c => c.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Ignore(c => c.DomainEvents);

        builder.HasIndex(c => c.DraweeCif).HasDatabaseName("ix_trade_inward_col_drawee");
        builder.HasIndex(c => c.Status).HasDatabaseName("ix_trade_inward_col_status");
    }
}
