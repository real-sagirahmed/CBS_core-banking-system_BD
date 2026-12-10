using CBS.Domain.Adc;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public sealed class AgentOutletConfiguration : IEntityTypeConfiguration<AgentOutlet>
{
    public void Configure(EntityTypeBuilder<AgentOutlet> builder)
    {
        builder.ToTable("AgentOutlets");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("AgentId").HasMaxLength(64);
        builder.Property(x => x.AgentName).HasMaxLength(160).IsRequired();
        builder.Property(x => x.OutletCode).HasMaxLength(40).IsRequired();
        builder.HasIndex(x => x.OutletCode).IsUnique();
        builder.Property(x => x.MotherBranchCode).HasMaxLength(32).IsRequired();
        builder.Property(x => x.District).HasMaxLength(80).IsRequired();
        builder.Property(x => x.NidNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.TradeLicenseNo).HasMaxLength(64).IsRequired();
        builder.Property(x => x.FloatAccountNumber)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(x => x.CurrentFloatBalance).HasPrecision(18, 2);
        builder.Property(x => x.MaxFloatCap).HasPrecision(18, 2);
        builder.Property(x => x.SingleTransactionLimit).HasPrecision(18, 2);
        builder.Property(x => x.DailyCashInLimit).HasPrecision(18, 2);
        builder.Property(x => x.DailyCashOutLimit).HasPrecision(18, 2);
        builder.Property(x => x.DailyCashInUsed).HasPrecision(18, 2);
        builder.Property(x => x.DailyCashOutUsed).HasPrecision(18, 2);
        builder.Property(x => x.TotalAccruedCommission).HasPrecision(18, 2);
        builder.Property(x => x.SuspensionReason).HasMaxLength(300);
        builder.Ignore(x => x.DomainEvents);
    }
}

public sealed class MfsWalletLinkConfiguration : IEntityTypeConfiguration<MfsWalletLink>
{
    public void Configure(EntityTypeBuilder<MfsWalletLink> builder)
    {
        builder.ToTable("MfsWalletLinks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("LinkId").HasMaxLength(64);
        builder.Property(x => x.CifNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.CifNumber);
        builder.Property(x => x.AccountNumber)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(x => x.WalletIdentifier).HasMaxLength(100).IsRequired();
        builder.Property(x => x.MaskedWalletIdentifier).HasMaxLength(100).IsRequired();
        builder.Property(x => x.DailyTransferLimit).HasPrecision(18, 2);
        builder.Property(x => x.DailyTransferUsed).HasPrecision(18, 2);
        builder.Property(x => x.MonthlyTransferLimit).HasPrecision(18, 2);
        builder.Property(x => x.MonthlyTransferUsed).HasPrecision(18, 2);
    }
}

public sealed class AdcChannelConfigConfiguration : IEntityTypeConfiguration<AdcChannelConfig>
{
    public void Configure(EntityTypeBuilder<AdcChannelConfig> builder)
    {
        builder.ToTable("AdcChannelConfigs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("ConfigId").HasMaxLength(80);
        builder.Property(x => x.PaymentMethodCode).HasMaxLength(40).IsRequired();
        builder.Property(x => x.ProductCode).HasMaxLength(40).IsRequired();
        builder.HasIndex(x => new { x.ChannelType, x.ProductCode }).IsUnique();
        builder.Property(x => x.SingleTransactionLimit).HasPrecision(18, 2);
        builder.Property(x => x.DailyTransactionLimit).HasPrecision(18, 2);
        builder.Property(x => x.SettlementGlAccountCode).HasMaxLength(32).IsRequired();
        builder.Property(x => x.FeeFlat).HasPrecision(18, 2);
        builder.Property(x => x.ForeignCurrencyCode).HasMaxLength(10).IsRequired();
        builder.Property(x => x.ChannelFxRateToBdt).HasPrecision(18, 6);
    }
}

public sealed class CardCmsProfileConfiguration : IEntityTypeConfiguration<CardCmsProfile>
{
    public void Configure(EntityTypeBuilder<CardCmsProfile> builder)
    {
        builder.ToTable("CardCmsProfiles");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("CardId").HasMaxLength(64);
        builder.Property(x => x.CardToken).HasMaxLength(128).IsRequired();
        builder.HasIndex(x => x.CardToken);
        builder.Property(x => x.MaskedPan).HasMaxLength(32).IsRequired();
        builder.Property(x => x.AccountNumber)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(x => x.CifNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.CifNumber);
        builder.Property(x => x.CardholderName).HasMaxLength(160).IsRequired();
        builder.Property(x => x.DailyAtmLimit).HasPrecision(18, 2);
        builder.Property(x => x.DailyPosLimit).HasPrecision(18, 2);
        builder.Property(x => x.ExpiryMonthYear).HasMaxLength(10).IsRequired();
        builder.Property(x => x.CmsSyncStatus).HasMaxLength(32).IsRequired();
        builder.Property(x => x.LastCmsSyncReference).HasMaxLength(80);
        builder.Property(x => x.BlockReason).HasMaxLength(300);
        builder.Ignore(x => x.DomainEvents);
    }
}

public sealed class AdcMfaChallengeConfiguration : IEntityTypeConfiguration<AdcMfaChallenge>
{
    public void Configure(EntityTypeBuilder<AdcMfaChallenge> builder)
    {
        builder.ToTable("AdcMfaChallenges");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("ChallengeId").HasMaxLength(64);
        builder.Property(x => x.CifNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.MaskedDestination).HasMaxLength(80).IsRequired();
        builder.Property(x => x.OtpHash).HasMaxLength(128).IsRequired();
    }
}

public sealed class AdcSecuritySessionConfiguration : IEntityTypeConfiguration<AdcSecuritySession>
{
    public void Configure(EntityTypeBuilder<AdcSecuritySession> builder)
    {
        builder.ToTable("AdcSecuritySessions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("SessionId").HasMaxLength(64);
        builder.Property(x => x.CifNumber).HasMaxLength(32).IsRequired();
    }
}

public sealed class CallCenterServiceTicketConfiguration : IEntityTypeConfiguration<CallCenterServiceTicket>
{
    public void Configure(EntityTypeBuilder<CallCenterServiceTicket> builder)
    {
        builder.ToTable("CallCenterServiceTickets");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("TicketId").HasMaxLength(64);
        builder.Property(x => x.CifNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.CifNumber);
        builder.Property(x => x.AccountNumber).HasMaxLength(32);
        builder.Property(x => x.Description).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.RelatedRrn).HasMaxLength(32);
        builder.Property(x => x.ResolutionNotes).HasMaxLength(1000);
        builder.Property(x => x.AssignedAgentId).HasMaxLength(64).IsRequired();
    }
}
