using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class PackingCreditFacilityConfiguration : IEntityTypeConfiguration<PackingCreditFacility>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public void Configure(EntityTypeBuilder<PackingCreditFacility> builder)
    {
        builder.ToTable("trade_packing_credit_facilities");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasColumnName("account_number")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(p => p.MasterLcNumber)
            .HasColumnName("master_lc_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.JobNumber)
            .HasColumnName("job_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.ExpNumber)
            .HasColumnName("exp_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.ExporterCif)
            .HasColumnName("exporter_cif")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.ExporterCustomerId)
            .HasColumnName("exporter_customer_id")
            .IsRequired();

        builder.Property(p => p.SanctionLimit)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("sanction_limit_json")
            .IsRequired();

        builder.Property(p => p.DisbursedAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("disbursed_amount_json")
            .IsRequired();

        builder.Property(p => p.OutstandingPrincipal)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("outstanding_principal_json")
            .IsRequired();

        builder.Property(p => p.AccruedInterest)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("accrued_interest_json")
            .IsRequired();

        builder.Property(p => p.InterestRate)
            .HasColumnName("interest_rate")
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(p => p.PenalRate)
            .HasColumnName("penal_rate")
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(p => p.BookingDate)
            .HasColumnName("booking_date")
            .IsRequired();

        builder.Property(p => p.TenorDays)
            .HasColumnName("tenor_days")
            .IsRequired();

        builder.Property(p => p.MaturityDate)
            .HasColumnName("maturity_date")
            .IsRequired();

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.FullySettledAtUtc)
            .HasColumnName("fully_settled_at_utc");

        builder.Property(p => p.ForcedLoanAccountNumber)
            .HasColumnName("forced_loan_account_number")
            .HasMaxLength(20);

        builder.Property(p => p.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.CheckerUserId)
            .HasColumnName("checker_user_id")
            .HasMaxLength(50);

        builder.Property(p => p.AuthorizedAtUtc)
            .HasColumnName("authorized_at_utc");

        builder.Ignore(p => p.DomainEvents);

        builder.HasIndex(p => p.MasterLcNumber).HasDatabaseName("ix_trade_pc_master_lc");
        builder.HasIndex(p => p.JobNumber).HasDatabaseName("ix_trade_pc_job");
        builder.HasIndex(p => p.Status).HasDatabaseName("ix_trade_pc_status");
    }
}
