using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class ExpRegulatoryTrackingConfiguration : IEntityTypeConfiguration<ExpRegulatoryTracking>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public void Configure(EntityTypeBuilder<ExpRegulatoryTracking> builder)
    {
        builder.ToTable("trade_exp_regulatory_trackings");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("exp_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(e => e.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(e => e.ExportLcOrContractNumber)
            .HasColumnName("export_lc_or_contract_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(e => e.ExporterCustomerId)
            .HasColumnName("exporter_customer_id")
            .IsRequired();

        builder.Property(e => e.DestinationCountry)
            .HasColumnName("destination_country")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.InvoiceAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("invoice_amount_json")
            .IsRequired();

        builder.Property(e => e.RealizedAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("realized_amount_json")
            .IsRequired();

        builder.Property(e => e.ShipmentDate)
            .HasColumnName("shipment_date")
            .IsRequired();

        builder.Property(e => e.RealizationDeadlineDate)
            .HasColumnName("realization_deadline_date")
            .IsRequired();

        builder.Property(e => e.FullyRealizedAtUtc)
            .HasColumnName("fully_realized_at_utc");

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.Phase)
            .HasConversion<string>()
            .HasColumnName("phase")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.CommodityDescription)
            .HasColumnName("commodity_description")
            .HasMaxLength(500);

        builder.Property(e => e.PortOfShipment)
            .HasColumnName("port_of_shipment")
            .HasMaxLength(100);

        builder.Property(e => e.PortOfDestination)
            .HasColumnName("port_of_destination")
            .HasMaxLength(100);

        builder.Property(e => e.UnitOfMeasurement)
            .HasColumnName("unit_of_measurement")
            .HasMaxLength(20);

        builder.Property(e => e.Quantity)
            .HasColumnName("quantity")
            .HasPrecision(18, 4);

        builder.Property(e => e.CertifiedAtUtc)
            .HasColumnName("certified_at_utc");

        builder.Property(e => e.CertifierUserId)
            .HasColumnName("certifier_user_id")
            .HasMaxLength(50);

        builder.Property(e => e.CustomsShippingBillNumber)
            .HasColumnName("customs_shipping_bill_number")
            .HasMaxLength(50);

        builder.Property(e => e.CustomsEndorsementDate)
            .HasColumnName("customs_endorsement_date");

        builder.Property(e => e.BillOfLadingOrAirwayNumber)
            .HasColumnName("bill_of_lading_or_airway_number")
            .HasMaxLength(50);

        builder.Property(e => e.CarrierVesselName)
            .HasColumnName("carrier_vessel_name")
            .HasMaxLength(100);

        builder.Property(e => e.ShippedGrossInvoiceValue)
            .HasConversion(
                v => v == null ? null : JsonSerializer.Serialize(v, JsonOptions),
                v => v == null ? null : JsonSerializer.Deserialize<Money>(v, JsonOptions))
            .HasColumnName("shipped_gross_invoice_value_json");

        builder.Property(e => e.EndorsedAtUtc)
            .HasColumnName("endorsed_at_utc");

        builder.Property(e => e.EndorserUserId)
            .HasColumnName("endorser_user_id")
            .HasMaxLength(50);

        builder.Property(e => e.LinkedPrcNumber)
            .HasColumnName("linked_prc_number")
            .HasMaxLength(50);

        builder.Property(e => e.ReportedToBangladeshBank)
            .HasColumnName("reported_to_bangladesh_bank")
            .IsRequired();

        builder.Property(e => e.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Ignore(e => e.DomainEvents);

        builder.HasIndex(e => e.BranchCode).HasDatabaseName("ix_trade_exp_branch");
        builder.HasIndex(e => e.Status).HasDatabaseName("ix_trade_exp_status");
        builder.HasIndex(e => e.RealizationDeadlineDate).HasDatabaseName("ix_trade_exp_deadline");
    }
}
