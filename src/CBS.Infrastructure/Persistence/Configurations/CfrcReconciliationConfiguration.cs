using System.Text.Json;
using CBS.Domain.ForeignRemittance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

// ARCHITECTURAL INTENT:
// EF Core Configuration for Module 5.3 CFRC EOD Nostro Reconciliation Aggregate Root and Items
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clause 5.3.5.
public class CfrcReconciliationBatchConfiguration : IEntityTypeConfiguration<CfrcReconciliationBatch>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public void Configure(EntityTypeBuilder<CfrcReconciliationBatch> builder)
    {
        builder.ToTable("cfrc_reconciliation_batches");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasColumnName("batch_id");

        builder.Property(b => b.BatchNumber)
            .HasColumnName("batch_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.BatchDate)
            .HasColumnName("batch_date")
            .IsRequired();

        builder.Property(b => b.NostroAccountCode)
            .HasColumnName("nostro_account_code")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.CurrencyCode)
            .HasColumnName("currency_code")
            .HasMaxLength(8)
            .IsRequired();

        builder.Property(b => b.TotalInwardAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("total_inward_amount_json")
            .IsRequired();

        builder.Property(b => b.TotalOutwardAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("total_outward_amount_json")
            .IsRequired();

        builder.Property(b => b.TotalDiscrepancyAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("total_discrepancy_amount_json")
            .IsRequired();

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(b => b.ReconciliationOfficerId)
            .HasColumnName("reconciliation_officer_id")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.ClosedAtUtc)
            .HasColumnName("closed_at_utc");

        builder.Ignore(b => b.TotalExecutedCount);
        builder.Ignore(b => b.TotalMatchedCount);

        builder.HasMany(b => b.Items)
            .WithOne()
            .HasForeignKey(i => i.BatchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(b => b.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(b => new { b.BatchDate, b.NostroAccountCode });
    }
}

public class CfrcReconciliationItemConfiguration : IEntityTypeConfiguration<CfrcReconciliationItem>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public void Configure(EntityTypeBuilder<CfrcReconciliationItem> builder)
    {
        builder.ToTable("cfrc_reconciliation_items");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Id)
            .HasColumnName("item_id");

        builder.Property(i => i.BatchId)
            .HasColumnName("batch_id")
            .IsRequired();

        builder.Property(i => i.ReferenceNumber)
            .HasColumnName("reference_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(i => i.Direction)
            .HasConversion<string>()
            .HasColumnName("direction")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(i => i.LedgerAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("ledger_amount_json")
            .IsRequired();

        builder.Property(i => i.StatementAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("statement_amount_json")
            .IsRequired();

        builder.Property(i => i.DiscrepancyAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("discrepancy_amount_json")
            .IsRequired();

        builder.Property(i => i.IsMatched)
            .HasColumnName("is_matched")
            .IsRequired();

        builder.Property(i => i.DiscrepancyNotes)
            .HasColumnName("discrepancy_notes")
            .HasMaxLength(500);

        builder.HasIndex(i => i.BatchId);
        builder.HasIndex(i => i.ReferenceNumber);
    }
}
