using CBS.Domain.Common;
using CBS.Domain.Enums;

namespace CBS.Domain.Customers;

/// <summary>
/// Tax and Government Duties Profile (BRPD Circular 12/2024 Module 8.1.4 &amp; 8.1.9).
/// </summary>
public sealed class CustomerTaxAndDutyProfile : Entity<string>
{
    public string ProfileId => Id;
    public string CifNumber { get; private set; } = null!;
    public GovtDutyRegistrationType DutyType { get; private set; }
    public string RegistrationNumber { get; private set; } = null!;
    public DateOnly IssueDate { get; private set; }
    public string TaxCircle { get; private set; } = null!;
    public string TaxZone { get; private set; } = null!;
    public string? LastAssessmentYear { get; private set; }
    public DateOnly? LastReturnSubmissionDate { get; private set; }
    public string? DocumentStorageUri { get; private set; }
    public ArtefactStorageMediaType StorageMediaType { get; private set; }
    public DateTime LastVerifiedAtUtc { get; private set; }

    private CustomerTaxAndDutyProfile() : base(string.Empty) { }

    public CustomerTaxAndDutyProfile(
        string profileId,
        string cifNumber,
        GovtDutyRegistrationType dutyType,
        string registrationNumber,
        DateOnly issueDate,
        string taxCircle,
        string taxZone,
        string? lastAssessmentYear = null,
        DateOnly? lastReturnSubmissionDate = null,
        string? documentStorageUri = null,
        ArtefactStorageMediaType storageMediaType = ArtefactStorageMediaType.OnPremObjectVault)
        : base(profileId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(profileId))
            throw new ArgumentException("Profile ID is required.", nameof(profileId));
        if (string.IsNullOrWhiteSpace(cifNumber))
            throw new ArgumentException("CIF Number is required.", nameof(cifNumber));
        if (string.IsNullOrWhiteSpace(registrationNumber))
            throw new ArgumentException("Tax/Duty registration number is required.", nameof(registrationNumber));

        CifNumber = cifNumber.Trim().ToUpperInvariant();
        DutyType = dutyType;
        RegistrationNumber = registrationNumber.Trim().ToUpperInvariant();
        IssueDate = issueDate;
        TaxCircle = taxCircle?.Trim() ?? string.Empty;
        TaxZone = taxZone?.Trim() ?? string.Empty;
        LastAssessmentYear = lastAssessmentYear?.Trim();
        LastReturnSubmissionDate = lastReturnSubmissionDate;
        DocumentStorageUri = documentStorageUri?.Trim();
        StorageMediaType = storageMediaType;
        LastVerifiedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string registrationNumber,
        DateOnly issueDate,
        string taxCircle,
        string taxZone,
        string? lastAssessmentYear,
        DateOnly? lastReturnSubmissionDate,
        string? documentStorageUri,
        ArtefactStorageMediaType storageMediaType)
    {
        if (string.IsNullOrWhiteSpace(registrationNumber))
            throw new ArgumentException("Registration number is required.", nameof(registrationNumber));

        RegistrationNumber = registrationNumber.Trim().ToUpperInvariant();
        IssueDate = issueDate;
        TaxCircle = taxCircle?.Trim() ?? string.Empty;
        TaxZone = taxZone?.Trim() ?? string.Empty;
        LastAssessmentYear = lastAssessmentYear?.Trim();
        LastReturnSubmissionDate = lastReturnSubmissionDate;
        DocumentStorageUri = documentStorageUri?.Trim();
        StorageMediaType = storageMediaType;
        LastVerifiedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>
/// Customer Profession and Employer/Business Profile (BRPD Circular 12/2024 Module 8.1.5).
/// </summary>
public sealed class CustomerProfessionProfile : Entity<string>
{
    public string ProfileId => Id;
    public string CifNumber { get; private set; } = null!;
    public string ProfessionName { get; private set; } = null!;
    public string BbSectorCode { get; private set; } = null!;
    public string EmployerOrBusinessName { get; private set; } = null!;
    public string AddressLine { get; private set; } = null!;
    public string PostalCode { get; private set; } = null!;
    public string District { get; private set; } = null!;
    public string CountryCode { get; private set; } = null!;
    public string? DocumentStorageUri { get; private set; }
    public DateOnly LastVerifiedDate { get; private set; }

    private CustomerProfessionProfile() : base(string.Empty) { }

    public CustomerProfessionProfile(
        string profileId,
        string cifNumber,
        string professionName,
        string bbSectorCode,
        string employerOrBusinessName,
        string addressLine,
        string postalCode,
        string district,
        string countryCode = "BGD",
        string? documentStorageUri = null,
        DateOnly? lastVerifiedDate = null)
        : base(profileId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(cifNumber))
            throw new ArgumentException("CIF Number is required.", nameof(cifNumber));
        if (string.IsNullOrWhiteSpace(professionName))
            throw new ArgumentException("Profession name is required.", nameof(professionName));
        if (string.IsNullOrWhiteSpace(bbSectorCode))
            throw new ArgumentException("Bangladesh Bank Sector Code is required.", nameof(bbSectorCode));

        CifNumber = cifNumber.Trim().ToUpperInvariant();
        ProfessionName = professionName.Trim();
        BbSectorCode = bbSectorCode.Trim();
        EmployerOrBusinessName = employerOrBusinessName?.Trim() ?? string.Empty;
        AddressLine = addressLine?.Trim() ?? string.Empty;
        PostalCode = postalCode?.Trim() ?? string.Empty;
        District = district?.Trim() ?? string.Empty;
        CountryCode = string.IsNullOrWhiteSpace(countryCode) ? "BGD" : countryCode.Trim().ToUpperInvariant();
        DocumentStorageUri = documentStorageUri?.Trim();
        LastVerifiedDate = lastVerifiedDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
    }

    public void Update(
        string professionName,
        string bbSectorCode,
        string employerOrBusinessName,
        string addressLine,
        string postalCode,
        string district,
        string countryCode,
        string? documentStorageUri,
        DateOnly lastVerifiedDate)
    {
        if (string.IsNullOrWhiteSpace(professionName))
            throw new ArgumentException("Profession name is required.", nameof(professionName));
        if (string.IsNullOrWhiteSpace(bbSectorCode))
            throw new ArgumentException("Bangladesh Bank Sector Code is required.", nameof(bbSectorCode));

        ProfessionName = professionName.Trim();
        BbSectorCode = bbSectorCode.Trim();
        EmployerOrBusinessName = employerOrBusinessName?.Trim() ?? string.Empty;
        AddressLine = addressLine?.Trim() ?? string.Empty;
        PostalCode = postalCode?.Trim() ?? string.Empty;
        District = district?.Trim() ?? string.Empty;
        CountryCode = string.IsNullOrWhiteSpace(countryCode) ? "BGD" : countryCode.Trim().ToUpperInvariant();
        DocumentStorageUri = documentStorageUri?.Trim();
        LastVerifiedDate = lastVerifiedDate;
    }
}

/// <summary>
/// Customer Source of Funds and Source of Wealth CDD Record (BRPD Circular 12/2024 Module 8.1.6).
/// </summary>
public sealed class CustomerSourceOfFundsRecord : Entity<string>
{
    public string RecordId => Id;
    public string CifNumber { get; private set; } = null!;
    public int SerialNumber { get; private set; }
    public SourceOfFundsType SourceType { get; private set; }
    public decimal MonthlyInflowBdt { get; private set; }
    public decimal MonthlyOutflowBdt { get; private set; }
    public decimal DeclaredAssetsValueBdt { get; private set; }
    public decimal DeclaredLiabilitiesValueBdt { get; private set; }
    public string? DocumentStorageUri { get; private set; }
    public DateOnly LastVerificationDate { get; private set; }

    private CustomerSourceOfFundsRecord() : base(string.Empty) { }

    public CustomerSourceOfFundsRecord(
        string recordId,
        string cifNumber,
        int serialNumber,
        SourceOfFundsType sourceType,
        decimal monthlyInflowBdt,
        decimal monthlyOutflowBdt,
        decimal declaredAssetsValueBdt,
        decimal declaredLiabilitiesValueBdt = 0m,
        string? documentStorageUri = null,
        DateOnly? lastVerificationDate = null)
        : base(recordId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(cifNumber))
            throw new ArgumentException("CIF Number is required.", nameof(cifNumber));
        if (serialNumber < 1)
            throw new ArgumentException("Serial number must be >= 1.", nameof(serialNumber));
        if (monthlyInflowBdt < 0 || monthlyOutflowBdt < 0 || declaredAssetsValueBdt < 0 || declaredLiabilitiesValueBdt < 0)
            throw new ArgumentException("Financial CDD amounts cannot be negative.");

        CifNumber = cifNumber.Trim().ToUpperInvariant();
        SerialNumber = serialNumber;
        SourceType = sourceType;
        MonthlyInflowBdt = monthlyInflowBdt;
        MonthlyOutflowBdt = monthlyOutflowBdt;
        DeclaredAssetsValueBdt = declaredAssetsValueBdt;
        DeclaredLiabilitiesValueBdt = declaredLiabilitiesValueBdt;
        DocumentStorageUri = documentStorageUri?.Trim();
        LastVerificationDate = lastVerificationDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
    }
}

/// <summary>
/// Enterprise Financial, Balance Sheet &amp; Factory Profile (BRPD Circular 12/2024 Module 8.1.7-k..t &amp; 8.1.10).
/// </summary>
public sealed class EnterpriseFinancialAndFactoryProfile : Entity<string>
{
    public string ProfileId => Id;
    public string CorporateCifNumber { get; private set; } = null!;
    public EnterpriseScaleType EnterpriseScale { get; private set; }
    public string BusinessSectorCategory { get; private set; } = null!;
    public string? FactoryAddressLine { get; private set; }
    public string? FactoryThanaUpazila { get; private set; }
    public string? FactoryDistrict { get; private set; }
    public string? FactoryPostalCode { get; private set; }
    public string FactoryCountryCode { get; private set; } = "BGD";
    public string? LandlineOrIptspNumber { get; private set; }
    public string BusinessOtpMobile { get; private set; } = null!;
    public string BusinessOtpEmail { get; private set; } = null!;
    public decimal FixedAssetsLandBuildingBdt { get; private set; }
    public decimal FixedAssetsOtherBdt { get; private set; }
    public decimal OperatingProfitBdt { get; private set; }
    public decimal NetProfitBdt { get; private set; }
    public string FinancialYear { get; private set; } = null!;
    public decimal? CrgScore { get; private set; }
    public string? ExternalCreditRating { get; private set; }
    public string? DocumentStorageUri { get; private set; }
    public DateOnly LastUpdatedDate { get; private set; }

    private EnterpriseFinancialAndFactoryProfile() : base(string.Empty) { }

    public EnterpriseFinancialAndFactoryProfile(
        string profileId,
        string corporateCifNumber,
        EnterpriseScaleType enterpriseScale,
        string businessSectorCategory,
        string? factoryAddressLine,
        string? factoryThanaUpazila,
        string? factoryDistrict,
        string? factoryPostalCode,
        string factoryCountryCode,
        string? landlineOrIptspNumber,
        string businessOtpMobile,
        string businessOtpEmail,
        decimal fixedAssetsLandBuildingBdt,
        decimal fixedAssetsOtherBdt,
        decimal operatingProfitBdt,
        decimal netProfitBdt,
        string financialYear,
        decimal? crgScore = null,
        string? externalCreditRating = null,
        string? documentStorageUri = null)
        : base(profileId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(corporateCifNumber))
            throw new ArgumentException("Corporate CIF Number is required.", nameof(corporateCifNumber));
        if (string.IsNullOrWhiteSpace(businessOtpMobile))
            throw new ArgumentException("Business OTP Mobile number is required (BRPD 8.1.7-q).", nameof(businessOtpMobile));
        if (string.IsNullOrWhiteSpace(businessOtpEmail))
            throw new ArgumentException("Business OTP Email is required (BRPD 8.1.7-r).", nameof(businessOtpEmail));
        if (fixedAssetsLandBuildingBdt < 0 || fixedAssetsOtherBdt < 0)
            throw new ArgumentException("Fixed asset values cannot be negative.");
        if (string.IsNullOrWhiteSpace(financialYear))
            throw new ArgumentException("Financial year is required.", nameof(financialYear));

        CorporateCifNumber = corporateCifNumber.Trim().ToUpperInvariant();
        EnterpriseScale = enterpriseScale;
        BusinessSectorCategory = businessSectorCategory.Trim();
        FactoryAddressLine = factoryAddressLine?.Trim();
        FactoryThanaUpazila = factoryThanaUpazila?.Trim();
        FactoryDistrict = factoryDistrict?.Trim();
        FactoryPostalCode = factoryPostalCode?.Trim();
        FactoryCountryCode = string.IsNullOrWhiteSpace(factoryCountryCode) ? "BGD" : factoryCountryCode.Trim().ToUpperInvariant();
        LandlineOrIptspNumber = landlineOrIptspNumber?.Trim();
        BusinessOtpMobile = businessOtpMobile.Trim();
        BusinessOtpEmail = businessOtpEmail.Trim();
        FixedAssetsLandBuildingBdt = fixedAssetsLandBuildingBdt;
        FixedAssetsOtherBdt = fixedAssetsOtherBdt;
        OperatingProfitBdt = operatingProfitBdt;
        NetProfitBdt = netProfitBdt;
        FinancialYear = financialYear.Trim();
        CrgScore = crgScore;
        ExternalCreditRating = externalCreditRating?.Trim();
        DocumentStorageUri = documentStorageUri?.Trim();
        LastUpdatedDate = DateOnly.FromDateTime(DateTime.UtcNow);
    }

    public void Update(
        EnterpriseScaleType enterpriseScale,
        string businessSectorCategory,
        string? factoryAddressLine,
        string? factoryThanaUpazila,
        string? factoryDistrict,
        string? factoryPostalCode,
        string factoryCountryCode,
        string? landlineOrIptspNumber,
        string businessOtpMobile,
        string businessOtpEmail,
        decimal fixedAssetsLandBuildingBdt,
        decimal fixedAssetsOtherBdt,
        decimal operatingProfitBdt,
        decimal netProfitBdt,
        string financialYear,
        decimal? crgScore,
        string? externalCreditRating,
        string? documentStorageUri)
    {
        if (fixedAssetsLandBuildingBdt < 0 || fixedAssetsOtherBdt < 0)
            throw new ArgumentException("Fixed asset values cannot be negative.");

        EnterpriseScale = enterpriseScale;
        BusinessSectorCategory = businessSectorCategory.Trim();
        FactoryAddressLine = factoryAddressLine?.Trim();
        FactoryThanaUpazila = factoryThanaUpazila?.Trim();
        FactoryDistrict = factoryDistrict?.Trim();
        FactoryPostalCode = factoryPostalCode?.Trim();
        FactoryCountryCode = string.IsNullOrWhiteSpace(factoryCountryCode) ? "BGD" : factoryCountryCode.Trim().ToUpperInvariant();
        LandlineOrIptspNumber = landlineOrIptspNumber?.Trim();
        BusinessOtpMobile = businessOtpMobile.Trim();
        BusinessOtpEmail = businessOtpEmail.Trim();
        FixedAssetsLandBuildingBdt = fixedAssetsLandBuildingBdt;
        FixedAssetsOtherBdt = fixedAssetsOtherBdt;
        OperatingProfitBdt = operatingProfitBdt;
        NetProfitBdt = netProfitBdt;
        FinancialYear = financialYear.Trim();
        CrgScore = crgScore;
        ExternalCreditRating = externalCreditRating?.Trim();
        DocumentStorageUri = documentStorageUri?.Trim();
        LastUpdatedDate = DateOnly.FromDateTime(DateTime.UtcNow);
    }
}
