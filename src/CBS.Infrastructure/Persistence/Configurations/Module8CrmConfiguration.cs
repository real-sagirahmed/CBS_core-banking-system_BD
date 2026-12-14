using CBS.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public sealed class CustomerTaxAndDutyProfileConfiguration : IEntityTypeConfiguration<CustomerTaxAndDutyProfile>
{
    public void Configure(EntityTypeBuilder<CustomerTaxAndDutyProfile> builder)
    {
        builder.ToTable("CustomerTaxAndDutyProfiles");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("ProfileId").HasMaxLength(80);
        builder.Property(x => x.CifNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => new { x.CifNumber, x.DutyType }).IsUnique();
        builder.Property(x => x.RegistrationNumber).HasMaxLength(64).IsRequired();
        builder.Property(x => x.TaxCircle).HasMaxLength(80).IsRequired();
        builder.Property(x => x.TaxZone).HasMaxLength(80).IsRequired();
        builder.Property(x => x.LastAssessmentYear).HasMaxLength(32);
        builder.Property(x => x.DocumentStorageUri).HasMaxLength(300);
    }
}

public sealed class CustomerProfessionProfileConfiguration : IEntityTypeConfiguration<CustomerProfessionProfile>
{
    public void Configure(EntityTypeBuilder<CustomerProfessionProfile> builder)
    {
        builder.ToTable("CustomerProfessionProfiles");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("ProfileId").HasMaxLength(80);
        builder.Property(x => x.CifNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.CifNumber).IsUnique();
        builder.Property(x => x.ProfessionName).HasMaxLength(120).IsRequired();
        builder.Property(x => x.BbSectorCode).HasMaxLength(20).IsRequired();
        builder.Property(x => x.EmployerOrBusinessName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.AddressLine).HasMaxLength(250).IsRequired();
        builder.Property(x => x.PostalCode).HasMaxLength(20).IsRequired();
        builder.Property(x => x.District).HasMaxLength(80).IsRequired();
        builder.Property(x => x.CountryCode).HasMaxLength(10).IsRequired();
        builder.Property(x => x.DocumentStorageUri).HasMaxLength(300);
    }
}

public sealed class CustomerSourceOfFundsRecordConfiguration : IEntityTypeConfiguration<CustomerSourceOfFundsRecord>
{
    public void Configure(EntityTypeBuilder<CustomerSourceOfFundsRecord> builder)
    {
        builder.ToTable("CustomerSourceOfFundsRecords");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("RecordId").HasMaxLength(80);
        builder.Property(x => x.CifNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.CifNumber);
        builder.Property(x => x.MonthlyInflowBdt).HasPrecision(18, 2);
        builder.Property(x => x.MonthlyOutflowBdt).HasPrecision(18, 2);
        builder.Property(x => x.DeclaredAssetsValueBdt).HasPrecision(18, 2);
        builder.Property(x => x.DeclaredLiabilitiesValueBdt).HasPrecision(18, 2);
        builder.Property(x => x.DocumentStorageUri).HasMaxLength(300);
    }
}

public sealed class EnterpriseFinancialAndFactoryProfileConfiguration : IEntityTypeConfiguration<EnterpriseFinancialAndFactoryProfile>
{
    public void Configure(EntityTypeBuilder<EnterpriseFinancialAndFactoryProfile> builder)
    {
        builder.ToTable("EnterpriseFinancialAndFactoryProfiles");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("ProfileId").HasMaxLength(80);
        builder.Property(x => x.CorporateCifNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.CorporateCifNumber).IsUnique();
        builder.Property(x => x.BusinessSectorCategory).HasMaxLength(120).IsRequired();
        builder.Property(x => x.FactoryAddressLine).HasMaxLength(250);
        builder.Property(x => x.FactoryThanaUpazila).HasMaxLength(80);
        builder.Property(x => x.FactoryDistrict).HasMaxLength(80);
        builder.Property(x => x.FactoryPostalCode).HasMaxLength(20);
        builder.Property(x => x.FactoryCountryCode).HasMaxLength(10).IsRequired();
        builder.Property(x => x.LandlineOrIptspNumber).HasMaxLength(32);
        builder.Property(x => x.BusinessOtpMobile).HasMaxLength(32).IsRequired();
        builder.Property(x => x.BusinessOtpEmail).HasMaxLength(160).IsRequired();
        builder.Property(x => x.FixedAssetsLandBuildingBdt).HasPrecision(18, 2);
        builder.Property(x => x.FixedAssetsOtherBdt).HasPrecision(18, 2);
        builder.Property(x => x.OperatingProfitBdt).HasPrecision(18, 2);
        builder.Property(x => x.NetProfitBdt).HasPrecision(18, 2);
        builder.Property(x => x.FinancialYear).HasMaxLength(20).IsRequired();
        builder.Property(x => x.CrgScore).HasPrecision(18, 2);
        builder.Property(x => x.ExternalCreditRating).HasMaxLength(32);
        builder.Property(x => x.DocumentStorageUri).HasMaxLength(300);
    }
}

public sealed class CustomerRelationshipLinkConfiguration : IEntityTypeConfiguration<CustomerRelationshipLink>
{
    public void Configure(EntityTypeBuilder<CustomerRelationshipLink> builder)
    {
        builder.ToTable("CustomerRelationshipLinks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("LinkId").HasMaxLength(64);
        builder.Property(x => x.PrimaryCifNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.PrimaryCifNumber);
        builder.Property(x => x.RelatedCifOrPersonId).HasMaxLength(64).IsRequired();
        builder.Property(x => x.RelatedPartyName).HasMaxLength(160).IsRequired();
        builder.Property(x => x.RelatedPartyNid).HasMaxLength(32);
        builder.Property(x => x.AccountNumber).HasMaxLength(32);
        builder.HasIndex(x => x.AccountNumber);
        builder.Property(x => x.ShareOrAllocationPercent).HasPrecision(18, 2);
    }
}

public sealed class TransactionBearerRecordConfiguration : IEntityTypeConfiguration<TransactionBearerRecord>
{
    public void Configure(EntityTypeBuilder<TransactionBearerRecord> builder)
    {
        builder.ToTable("TransactionBearerRecords");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("BearerId").HasMaxLength(64);
        builder.Property(x => x.AccountNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.AccountNumber);
        builder.Property(x => x.CustomerCif).HasMaxLength(32).IsRequired();
        builder.Property(x => x.BearerName).HasMaxLength(160).IsRequired();
        builder.Property(x => x.PhotoIdNumber).HasMaxLength(40).IsRequired();
        builder.HasIndex(x => x.PhotoIdNumber);
        builder.Property(x => x.BearerAddress).HasMaxLength(250).IsRequired();
        builder.Property(x => x.MobileNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.DocumentStorageUri).HasMaxLength(300);
        builder.Property(x => x.TransactionReference).HasMaxLength(64);
        builder.Property(x => x.RecordedByUserId).HasMaxLength(64).IsRequired();
    }
}

public sealed class CustomerPhotoArtefactConfiguration : IEntityTypeConfiguration<CustomerPhotoArtefact>
{
    public void Configure(EntityTypeBuilder<CustomerPhotoArtefact> builder)
    {
        builder.ToTable("CustomerPhotoArtefacts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("ArtefactId").HasMaxLength(64);
        builder.Property(x => x.CifNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.CifNumber);
        builder.Property(x => x.AccountNumber).HasMaxLength(32);
        builder.HasIndex(x => x.AccountNumber);
        builder.Property(x => x.SignatoryName).HasMaxLength(160).IsRequired();
        builder.Property(x => x.StorageUri).HasMaxLength(300).IsRequired();
        builder.Property(x => x.ChecksumSha256).HasMaxLength(128).IsRequired();
        builder.Property(x => x.CapturedByUserId).HasMaxLength(64).IsRequired();
    }
}

public sealed class SignatureViewAuditLogConfiguration : IEntityTypeConfiguration<SignatureViewAuditLog>
{
    public void Configure(EntityTypeBuilder<SignatureViewAuditLog> builder)
    {
        builder.ToTable("SignatureViewAuditLogs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("LogId").HasMaxLength(64);
        builder.Property(x => x.AccountNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.AccountNumber);
        builder.Property(x => x.CustomerCif).HasMaxLength(32).IsRequired();
        builder.Property(x => x.ViewedByUserId).HasMaxLength(64).IsRequired();
        builder.Property(x => x.BranchCode).HasMaxLength(32).IsRequired();
        builder.Property(x => x.SourceWorkstationIp).HasMaxLength(64).IsRequired();
        builder.Property(x => x.WorkstationId).HasMaxLength(64).IsRequired();
        builder.HasIndex(x => x.ViewedAtUtc);
    }
}

public sealed class CustomerProfileChangeLogConfiguration : IEntityTypeConfiguration<CustomerProfileChangeLog>
{
    public void Configure(EntityTypeBuilder<CustomerProfileChangeLog> builder)
    {
        builder.ToTable("CustomerProfileChangeLogs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("ChangeLogId").HasMaxLength(64);
        builder.Property(x => x.CifNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.CifNumber);
        builder.Property(x => x.FieldName).HasMaxLength(80).IsRequired();
        builder.Property(x => x.PreviousValue).HasMaxLength(500);
        builder.Property(x => x.NewValue).HasMaxLength(500);
        builder.Property(x => x.Reason).HasMaxLength(300).IsRequired();
        builder.Property(x => x.ModifiedByUserId).HasMaxLength(64).IsRequired();
        builder.Property(x => x.ApprovedByCheckerId).HasMaxLength(64);
        builder.Property(x => x.WorkstationIp).HasMaxLength(64).IsRequired();
    }
}
