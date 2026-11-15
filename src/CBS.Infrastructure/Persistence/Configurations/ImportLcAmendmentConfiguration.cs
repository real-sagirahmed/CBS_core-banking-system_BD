using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class ImportLcAmendmentConfiguration : IEntityTypeConfiguration<ImportLcAmendment>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public void Configure(EntityTypeBuilder<ImportLcAmendment> builder)
    {
        builder.ToTable("trade_lc_amendments");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.LcNumber)
            .HasColumnName("lc_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(a => a.AmendmentNumber)
            .HasColumnName("amendment_number")
            .IsRequired();

        builder.Property(a => a.AmendmentDate)
            .HasColumnName("amendment_date")
            .IsRequired();

        builder.Property(a => a.AmountDelta)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("amount_delta_json")
            .IsRequired();

        builder.Property(a => a.NewExpiryDate)
            .HasColumnName("new_expiry_date");

        builder.Property(a => a.NewShipmentDate)
            .HasColumnName("new_shipment_date");

        builder.Property(a => a.Narrative)
            .HasColumnName("narrative")
            .HasMaxLength(1000);

        builder.Property(a => a.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.CheckerUserId)
            .HasColumnName("checker_user_id")
            .HasMaxLength(50);

        builder.Property(a => a.AuthorizedAtUtc)
            .HasColumnName("authorized_at_utc");

        builder.Property(a => a.Mt707Message)
            .HasConversion(
                v => v == null ? null : JsonSerializer.Serialize(v, JsonOptions),
                v => v == null ? null : JsonSerializer.Deserialize<SwiftMt707Message>(v, JsonOptions))
            .HasColumnName("mt707_message_json");

        builder.Ignore(a => a.IsAuthorized);

        builder.HasIndex(a => new { a.LcNumber, a.AmendmentNumber })
            .IsUnique()
            .HasDatabaseName("ix_trade_lc_amendment_num");
    }
}
