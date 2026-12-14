using CBS.Domain.Enums;

namespace CBS.Application.Customers.DTOs;

// --- 1. Multi-Criteria Search DTOs ---
public sealed record CustomerSearchSummaryDto(
    string CifNumber,
    string FullName,
    CustomerType CustomerType,
    CustomerLifecycleStatus LifecycleStatus,
    string? NationalId,
    string MobileNumber,
    string SectorCode,
    string District,
    string? CorporateGroupId,
    CustomerRiskLevel RiskLevel);

public sealed record CorporateGroupSearchSummaryDto(
    string GroupId,
    string GroupName,
    string ParentCifNumber,
    int MemberCount,
    decimal StatutoryGroupLimitBdt);

// --- 2. Extended CDD Sub-Profiles ---
public sealed record UpsertTaxAndDutyProfileRequest(
    GovtDutyRegistrationType DutyType,
    string RegistrationNumber,
    DateOnly IssueDate,
    string TaxCircle,
    string TaxZone,
    string? LastAssessmentYear = null,
    DateOnly? LastReturnSubmissionDate = null,
    string? DocumentStorageUri = null,
    ArtefactStorageMediaType StorageMediaType = ArtefactStorageMediaType.OnPremObjectVault);

public sealed record TaxAndDutyProfileDto(
    string ProfileId,
    string CifNumber,
    GovtDutyRegistrationType DutyType,
    string RegistrationNumber,
    DateOnly IssueDate,
    string TaxCircle,
    string TaxZone,
    string? LastAssessmentYear,
    DateOnly? LastReturnSubmissionDate,
    string? DocumentStorageUri,
    ArtefactStorageMediaType StorageMediaType,
    DateTime LastVerifiedAtUtc);

public sealed record UpsertProfessionProfileRequest(
    string ProfessionName,
    string BbSectorCode,
    string EmployerOrBusinessName,
    string AddressLine,
    string PostalCode,
    string District,
    string CountryCode = "BGD",
    string? DocumentStorageUri = null,
    DateOnly? LastVerifiedDate = null);

public sealed record ProfessionProfileDto(
    string ProfileId,
    string CifNumber,
    string ProfessionName,
    string BbSectorCode,
    string EmployerOrBusinessName,
    string AddressLine,
    string PostalCode,
    string District,
    string CountryCode,
    string? DocumentStorageUri,
    DateOnly LastVerifiedDate);

public sealed record AddSourceOfFundsRequest(
    int SerialNumber,
    SourceOfFundsType SourceType,
    decimal MonthlyInflowBdt,
    decimal MonthlyOutflowBdt,
    decimal DeclaredAssetsValueBdt,
    decimal DeclaredLiabilitiesValueBdt = 0m,
    string? DocumentStorageUri = null,
    DateOnly? LastVerificationDate = null);

public sealed record SourceOfFundsDto(
    string RecordId,
    string CifNumber,
    int SerialNumber,
    SourceOfFundsType SourceType,
    decimal MonthlyInflowBdt,
    decimal MonthlyOutflowBdt,
    decimal DeclaredAssetsValueBdt,
    decimal DeclaredLiabilitiesValueBdt,
    string? DocumentStorageUri,
    DateOnly LastVerificationDate);

public sealed record UpsertEnterpriseFinancialProfileRequest(
    EnterpriseScaleType EnterpriseScale,
    string BusinessSectorCategory,
    string? FactoryAddressLine,
    string? FactoryThanaUpazila,
    string? FactoryDistrict,
    string? FactoryPostalCode,
    string FactoryCountryCode,
    string? LandlineOrIptspNumber,
    string BusinessOtpMobile,
    string BusinessOtpEmail,
    decimal FixedAssetsLandBuildingBdt,
    decimal FixedAssetsOtherBdt,
    decimal OperatingProfitBdt,
    decimal NetProfitBdt,
    string FinancialYear,
    decimal? CrgScore = null,
    string? ExternalCreditRating = null,
    string? DocumentStorageUri = null);

public sealed record EnterpriseFinancialProfileDto(
    string ProfileId,
    string CorporateCifNumber,
    EnterpriseScaleType EnterpriseScale,
    string BusinessSectorCategory,
    string? FactoryAddressLine,
    string? FactoryThanaUpazila,
    string? FactoryDistrict,
    string? FactoryPostalCode,
    string FactoryCountryCode,
    string? LandlineOrIptspNumber,
    string BusinessOtpMobile,
    string BusinessOtpEmail,
    decimal FixedAssetsLandBuildingBdt,
    decimal FixedAssetsOtherBdt,
    decimal OperatingProfitBdt,
    decimal NetProfitBdt,
    string FinancialYear,
    decimal? CrgScore,
    string? ExternalCreditRating,
    string? DocumentStorageUri,
    DateOnly LastUpdatedDate);

// --- 3. Relationships & Bearer ---
public sealed record LinkCustomerRelationshipRequest(
    string PrimaryCifNumber,
    string RelatedCifOrPersonId,
    string RelatedPartyName,
    string? RelatedPartyNid,
    CustomerRelationshipType RelationshipType,
    string? AccountNumber = null,
    decimal? ShareOrAllocationPercent = null);

public sealed record CustomerRelationshipLinkDto(
    string LinkId,
    string PrimaryCifNumber,
    string RelatedCifOrPersonId,
    string RelatedPartyName,
    string? RelatedPartyNid,
    CustomerRelationshipType RelationshipType,
    string? AccountNumber,
    decimal? ShareOrAllocationPercent,
    bool IsActive,
    DateTime CreatedAtUtc);

public sealed record RegisterTransactionBearerRequest(
    string AccountNumber,
    string CustomerCif,
    string BearerName,
    IdentificationDocumentType PhotoIdType,
    string PhotoIdNumber,
    string BearerAddress,
    string MobileNumber,
    BearerRelationshipType Relationship,
    string RecordedByUserId,
    string? DocumentStorageUri = null,
    string? TransactionReference = null);

public sealed record TransactionBearerDto(
    string BearerId,
    string AccountNumber,
    string CustomerCif,
    string BearerName,
    IdentificationDocumentType PhotoIdType,
    string PhotoIdNumber,
    string BearerAddress,
    string MobileNumber,
    BearerRelationshipType Relationship,
    string? DocumentStorageUri,
    string? TransactionReference,
    string RecordedByUserId,
    DateTime RecordedAtUtc);

// --- 4. Photo Artefacts, Signature View Audit & Profile Change History ---
public sealed record RegisterCustomerPhotoRequest(
    string CifNumber,
    string? AccountNumber,
    string SignatoryName,
    ArtefactStorageMediaType StorageMediaType,
    string StorageUri,
    long CompressedSizeBytes,
    string ChecksumSha256,
    string CapturedByUserId);

public sealed record CustomerPhotoArtefactDto(
    string ArtefactId,
    string CifNumber,
    string? AccountNumber,
    string SignatoryName,
    ArtefactStorageMediaType StorageMediaType,
    string StorageUri,
    long CompressedSizeBytes,
    string ChecksumSha256,
    string CapturedByUserId,
    DateTime CapturedAtUtc);

public sealed record RecordSignatureViewRequest(
    Guid? SignatureId,
    string ViewedByUserId,
    string BranchCode,
    string SourceWorkstationIp,
    string WorkstationId);

public sealed record SignatureViewAuditDto(
    string LogId,
    string AccountNumber,
    string CustomerCif,
    Guid? SignatureId,
    string ViewedByUserId,
    string BranchCode,
    string SourceWorkstationIp,
    string WorkstationId,
    DateTime ViewedAtUtc);

public sealed record UpdateCustomerProfileRequest(
    string? NewMobileNumber,
    string? NewEmailAddress,
    string? NewStreetAddress,
    string? NewThanaOrUpazila,
    string? NewDistrict,
    string? NewPostalCode,
    CustomerLifecycleStatus? NewStatus,
    string Reason,
    string ModifiedByUserId,
    string? ApprovedByCheckerId = null,
    string WorkstationIp = "127.0.0.1");

public sealed record CustomerProfileChangeLogDto(
    string ChangeLogId,
    string CifNumber,
    CustomerChangeCategory Category,
    string FieldName,
    string? PreviousValue,
    string? NewValue,
    string Reason,
    string ModifiedByUserId,
    string? ApprovedByCheckerId,
    string WorkstationIp,
    DateTime ChangedAtUtc);

// --- 5. CRM 8.1.18 Analytical & Regulatory Reports ---
public sealed record CrmSegmentationReportDto(
    int TotalCustomers,
    IReadOnlyDictionary<string, int> ByStatus,
    IReadOnlyDictionary<string, int> ByGender,
    IReadOnlyDictionary<string, int> BySector,
    IReadOnlyDictionary<string, int> ByDistrict,
    IReadOnlyDictionary<string, int> ByAgeBracket);

public sealed record AssetLiabilityProfitabilityReportDto(
    string TargetId,
    bool IsCorporateGroup,
    int MemberCifCount,
    decimal TotalDepositsBdt,
    decimal TotalLoansOutstandingBdt,
    decimal NetAssetPositionBdt,
    decimal TotalAccruedDepositInterestBdt,
    decimal TotalAccruedLoanInterestBdt,
    decimal TotalHoveringAndLoanChargesBdt);

public sealed record CrmConsolidatedRiskReportDto(
    string CifNumber,
    string CustomerName,
    CustomerLifecycleStatus LifecycleStatus,
    CustomerRiskLevel RiskLevel,
    PepStatus PepStatus,
    SanctionStatus SanctionStatus,
    FatcaClassification FatcaStatus,
    string? LatestCrgGrade,
    string? LatestIcrrGrade,
    bool IsTpBreached,
    int ExpiredDocumentCount);

public sealed record CustomerCorrelationReportDto(
    string SubjectId,
    IReadOnlyList<CustomerRelationshipLinkDto> DirectRelationships,
    IReadOnlyList<string> GroupMemberCifs,
    IReadOnlyList<string> BeneficialOwnerNames);
