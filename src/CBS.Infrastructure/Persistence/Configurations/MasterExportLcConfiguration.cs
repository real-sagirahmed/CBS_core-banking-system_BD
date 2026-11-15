using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class MasterExportLcConfiguration : IEntityTypeConfiguration<MasterExportLc>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public void Configure(EntityTypeBuilder<MasterExportLc> builder)
    {
        builder.ToTable("master_export_lcs");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .HasColumnName("master_lc_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.ContractType)
            .HasConversion<string>()
            .HasColumnName("contract_type")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.ExporterCif)
            .HasConversion(v => v.Value, v => new CifNumber(v))
            .HasColumnName("exporter_cif")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.IssuingBankBic)
            .HasColumnName("issuing_bank_bic")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.IssuingBankName)
            .HasColumnName("issuing_bank_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.BuyerName)
            .HasColumnName("buyer_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.BuyerCountry)
            .HasColumnName("buyer_country")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(m => m.TotalAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("total_amount_json")
            .IsRequired();

        builder.Property(m => m.ValueAdditionPercentage)
            .HasColumnName("value_addition_percentage")
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(m => m.CumulativeB2bAllocatedAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("cumulative_b2b_allocated_amount_json")
            .IsRequired();

        builder.Property(m => m.IssueDate)
            .HasColumnName("issue_date")
            .IsRequired();

        builder.Property(m => m.ExpiryDate)
            .HasColumnName("expiry_date")
            .IsRequired();

        builder.Property(m => m.LatestShipmentDate)
            .HasColumnName("latest_shipment_date")
            .IsRequired();

        builder.Property(m => m.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(m => m.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.CheckerUserId)
            .HasColumnName("checker_user_id")
            .HasMaxLength(50);

        builder.Property(m => m.AuthorizedAtUtc)
            .HasColumnName("authorized_at_utc");

        builder.Property(m => m.ReplacedContractRef)
            .HasColumnName("replaced_contract_ref")
            .HasMaxLength(50);

        builder.Property(m => m.JobNumber)
            .HasColumnName("job_number")
            .HasMaxLength(50);

        builder.Property(m => m.ErcNumber)
            .HasColumnName("erc_number")
            .HasMaxLength(50);

        builder.Property(m => m.IsErcValid)
            .HasColumnName("is_erc_valid")
            .IsRequired();

        builder.Property(m => m.ErcExpiryDate)
            .HasColumnName("erc_expiry_date");

        builder.Property(m => m.TradeLicenseNumber)
            .HasColumnName("trade_license_number")
            .HasMaxLength(50);

        builder.Property(m => m.IsTradeLicenseValid)
            .HasColumnName("is_trade_license_valid")
            .IsRequired();

        builder.Property(m => m.ConfirmationType)
            .HasConversion<string>()
            .HasColumnName("confirmation_type")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.ConfirmingBankBic)
            .HasColumnName("confirming_bank_bic")
            .HasMaxLength(20);

        builder.Property(m => m.IsTransferable)
            .HasColumnName("is_transferable")
            .IsRequired();

        builder.Property(m => m.TransferredAmount)
            .HasConversion(
                v => v == null ? null : JsonSerializer.Serialize(v, JsonOptions),
                v => v == null ? null : JsonSerializer.Deserialize<Money>(v, JsonOptions))
            .HasColumnName("transferred_amount_json");

        builder.Property(m => m.CentralBankTransferPermitRef)
            .HasColumnName("central_bank_transfer_permit_ref")
            .HasMaxLength(100);

        builder.Property(m => m.TransferCommissionBdt)
            .HasColumnName("transfer_commission_bdt")
            .HasPrecision(18, 2);

        builder.Property(m => m.BuyerCreditRating)
            .HasColumnName("buyer_credit_rating")
            .HasMaxLength(50);

        builder.Property(m => m.BuyerRatingAgency)
            .HasColumnName("buyer_rating_agency")
            .HasMaxLength(100);

        builder.Property(m => m.LienStatus)
            .HasConversion<string>()
            .HasColumnName("lien_status")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.CumulativePackingCreditAllocatedAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("cumulative_pc_allocated_amount_json")
            .IsRequired();

        builder.Ignore(m => m.MaxPermissibleB2bAmount);
        builder.Ignore(m => m.RemainingB2bCapacity);
        builder.Ignore(m => m.DomainEvents);

        builder.HasIndex(m => m.JobNumber).HasDatabaseName("ix_master_export_lc_job");
    }
}
