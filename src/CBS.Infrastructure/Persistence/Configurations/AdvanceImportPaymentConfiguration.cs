using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class AdvanceImportPaymentConfiguration : IEntityTypeConfiguration<AdvanceImportPayment>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public void Configure(EntityTypeBuilder<AdvanceImportPayment> builder)
    {
        builder.ToTable("trade_advance_import_payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("advance_reference")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(p => p.ApplicantId)
            .HasColumnName("applicant_id")
            .IsRequired();

        builder.Property(p => p.BeneficiaryName)
            .HasColumnName("beneficiary_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.BeneficiaryAddress)
            .HasColumnName("beneficiary_address")
            .HasMaxLength(500);

        builder.Property(p => p.BeneficiaryCountry)
            .HasColumnName("beneficiary_country")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.BeneficiaryBankBic)
            .HasColumnName("beneficiary_bank_bic")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.ProformaInvoiceNumber)
            .HasColumnName("proforma_invoice_number")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.RemittanceAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("remittance_amount_json")
            .IsRequired();

        builder.Property(p => p.RemittanceDate)
            .HasColumnName("remittance_date")
            .IsRequired();

        builder.Property(p => p.BangladeshBankApprovalReference)
            .HasColumnName("bb_approval_reference")
            .HasMaxLength(100);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.TaggedBillOfEntryNumber)
            .HasColumnName("tagged_boe_number")
            .HasMaxLength(64);

        builder.Property(p => p.BillOfEntryTaggedAtUtc)
            .HasColumnName("boe_tagged_at_utc");

        builder.Property(p => p.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.CheckerUserId)
            .HasColumnName("checker_user_id")
            .HasMaxLength(50);

        builder.Property(p => p.AuthorizedAtUtc)
            .HasColumnName("authorized_at_utc");

        builder.Property(p => p.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Ignore(p => p.DomainEvents);

        builder.HasIndex(p => p.ApplicantId).HasDatabaseName("ix_trade_adv_applicant");
        builder.HasIndex(p => p.Status).HasDatabaseName("ix_trade_adv_status");
    }
}
