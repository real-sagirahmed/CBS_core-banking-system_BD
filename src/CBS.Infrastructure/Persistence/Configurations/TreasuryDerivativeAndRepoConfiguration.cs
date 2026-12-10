using System.Text.Json;
using CBS.Domain.Treasury;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class TreasuryDerivativeAndRepoConfiguration : IEntityTypeConfiguration<TreasuryDerivativeAndRepoContract>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public void Configure(EntityTypeBuilder<TreasuryDerivativeAndRepoContract> builder)
    {
        builder.ToTable("treasury_derivative_repo_contracts");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("contract_reference").HasMaxLength(64).IsRequired();
        builder.Property(c => c.ContractType).HasConversion<string>().HasColumnName("contract_type").HasMaxLength(40).IsRequired();
        builder.Property(c => c.Direction).HasConversion<string>().HasColumnName("direction").HasMaxLength(20).IsRequired();
        builder.Property(c => c.CounterpartyBankBic).HasColumnName("counterparty_bank_bic").HasMaxLength(20).IsRequired();
        builder.Property(c => c.CounterpartyName).HasColumnName("counterparty_name").HasMaxLength(200).IsRequired();

        builder.Property(c => c.NotionalOrPrincipal)
            .HasConversion(v => JsonSerializer.Serialize(v, JsonOptions), v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("notional_or_principal_json")
            .IsRequired();

        builder.Property(c => c.FixedOrRepoRate).HasColumnName("fixed_or_repo_rate").HasPrecision(9, 4);
        builder.Property(c => c.FloatingBenchmark).HasColumnName("floating_benchmark").HasMaxLength(40);
        builder.Property(c => c.FixedBenchmarkRate).HasColumnName("fixed_benchmark_rate").HasPrecision(9, 4);
        builder.Property(c => c.DayCountBase).HasColumnName("day_count_base").IsRequired();
        builder.Property(c => c.StartDate).HasColumnName("start_date").IsRequired();
        builder.Property(c => c.MaturityDate).HasColumnName("maturity_date").IsRequired();
        builder.Property(c => c.CollateralIsin).HasColumnName("collateral_isin").HasMaxLength(30);
        builder.Property(c => c.CollateralFaceValue).HasColumnName("collateral_face_value").HasPrecision(18, 2);
        builder.Property(c => c.HaircutPercentage).HasColumnName("haircut_percentage").HasPrecision(6, 2);

        builder.Property(c => c.RepurchaseAmount)
            .HasConversion(v => v == null ? null : JsonSerializer.Serialize(v, JsonOptions), v => string.IsNullOrWhiteSpace(v) ? null : JsonSerializer.Deserialize<Money>(v, JsonOptions))
            .HasColumnName("repurchase_amount_json");

        builder.Property(c => c.NetSettlementAmount)
            .HasConversion(v => v == null ? null : JsonSerializer.Serialize(v, JsonOptions), v => string.IsNullOrWhiteSpace(v) ? null : JsonSerializer.Deserialize<Money>(v, JsonOptions))
            .HasColumnName("net_settlement_amount_json");

        builder.Property(c => c.SettlementDirection).HasColumnName("settlement_direction").HasMaxLength(40);
        builder.Property(c => c.Status).HasConversion<string>().HasColumnName("status").HasMaxLength(30).IsRequired();
        builder.Property(c => c.BranchCode).HasColumnName("branch_code").HasMaxLength(10).IsRequired();
        builder.Property(c => c.CreatedByUserId).HasColumnName("created_by_user_id").HasMaxLength(50).IsRequired();
        builder.Property(c => c.SettledByUserId).HasColumnName("settled_by_user_id").HasMaxLength(50);
        builder.Property(c => c.SettledAtUtc).HasColumnName("settled_at_utc");

        builder.Ignore(c => c.DomainEvents);
    }
}

public class TreasuryCounterpartySsiConfiguration : IEntityTypeConfiguration<TreasuryCounterpartySsi>
{
    public void Configure(EntityTypeBuilder<TreasuryCounterpartySsi> builder)
    {
        builder.ToTable("treasury_counterparty_ssis");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).HasColumnName("ssi_id").IsRequired();
        builder.Property(s => s.CounterpartyBankBic).HasColumnName("counterparty_bank_bic").HasMaxLength(20).IsRequired();
        builder.Property(s => s.Currency).HasColumnName("currency").HasMaxLength(10).IsRequired();
        builder.Property(s => s.CorrespondentBic).HasColumnName("correspondent_bic").HasMaxLength(20).IsRequired();
        builder.Property(s => s.NostroAccountNumber).HasColumnName("nostro_account_number").HasMaxLength(50).IsRequired();
        builder.Property(s => s.RoutingInfo).HasColumnName("routing_info").HasMaxLength(200);
        builder.Property(s => s.IsDefault).HasColumnName("is_default").IsRequired();
        builder.Property(s => s.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(s => s.ApprovedByUserId).HasColumnName("approved_by_user_id").HasMaxLength(50).IsRequired();
        builder.Property(s => s.UpdatedAtUtc).HasColumnName("updated_at_utc").IsRequired();

        builder.Ignore(s => s.DomainEvents);
    }
}
