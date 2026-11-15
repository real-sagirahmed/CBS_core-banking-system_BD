// ARCHITECTURAL INTENT: EF Core configuration for QuardPartSettlementRecord entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clause 4.3.8.

using CBS.Domain.Enums;
using CBS.Domain.Lending.Quard;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class QuardPartSettlementRecordConfiguration : IEntityTypeConfiguration<QuardPartSettlementRecord>
{
    public void Configure(EntityTypeBuilder<QuardPartSettlementRecord> builder)
    {
        builder.ToTable("quard_part_settlement_records");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").IsRequired();

        builder.Property(p => p.LoanAccountNumber)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasColumnName("loan_account_number")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(p => p.SettlementAmount)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("settlement_amount_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.Option)
            .HasConversion<string>()
            .HasColumnName("settlement_option")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(p => p.SettlementDate).HasColumnName("settlement_date").IsRequired();

        builder.Property(p => p.PreSettlementPrincipal)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("pre_settlement_principal_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.PostSettlementPrincipal)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("post_settlement_principal_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.PreSettlementTenorMonths).HasColumnName("pre_settlement_tenor_months").IsRequired();
        builder.Property(p => p.PostSettlementTenorMonths).HasColumnName("post_settlement_tenor_months").IsRequired();

        builder.Property(p => p.PreSettlementInstallment)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("pre_settlement_installment_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.PostSettlementInstallment)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("post_settlement_installment_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.ProcessedByUserId).HasColumnName("processed_by_user_id").HasMaxLength(64).IsRequired();
        builder.Property(p => p.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(p => p.LoanAccountNumber);
        builder.HasIndex(p => p.SettlementDate);
    }
}
