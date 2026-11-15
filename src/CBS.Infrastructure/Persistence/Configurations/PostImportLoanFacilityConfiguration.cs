using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class PostImportLoanFacilityConfiguration : IEntityTypeConfiguration<PostImportLoanFacility>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public void Configure(EntityTypeBuilder<PostImportLoanFacility> builder)
    {
        builder.ToTable("trade_post_import_loans");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id)
            .HasColumnName("loan_account_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(l => l.CustomerCif)
            .HasColumnName("customer_cif")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(l => l.LcNumber)
            .HasColumnName("lc_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(l => l.BillNumber)
            .HasColumnName("bill_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(l => l.LoanType)
            .HasConversion<string>()
            .HasColumnName("loan_type")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(l => l.SanctionedAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("sanctioned_amount_json")
            .IsRequired();

        builder.Property(l => l.OutstandingPrincipal)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("outstanding_principal_json")
            .IsRequired();

        builder.Property(l => l.AccruedInterest)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("accrued_interest_json")
            .IsRequired();

        builder.Property(l => l.InterestRate)
            .HasColumnName("interest_rate")
            .HasPrecision(5, 2);

        builder.Property(l => l.DisbursementDate)
            .HasColumnName("disbursement_date")
            .IsRequired();

        builder.Property(l => l.MaturityDate)
            .HasColumnName("maturity_date")
            .IsRequired();

        builder.Property(l => l.TenorDays)
            .HasColumnName("tenor_days")
            .IsRequired();

        builder.Property(l => l.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(l => l.DisbursedByUserId)
            .HasColumnName("disbursed_by_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(l => l.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(l => l.FullyLiquidatedAtUtc)
            .HasColumnName("fully_liquidated_at_utc");

        builder.Ignore(l => l.DomainEvents);

        builder.HasIndex(l => l.CustomerCif).HasDatabaseName("ix_trade_post_loan_cif");
        builder.HasIndex(l => l.LcNumber).HasDatabaseName("ix_trade_post_loan_lc");
        builder.HasIndex(l => l.BillNumber).HasDatabaseName("ix_trade_post_loan_bill");
    }
}
