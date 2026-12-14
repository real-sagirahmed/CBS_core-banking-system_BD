namespace CBS.Domain.Enums;

public enum MandateOperationalRule
{
    Singly = 1,
    EitherOrSurvivor = 2,
    JointlyAll = 3,
    JointlyAnyTwo = 4,
    ManagingDirectorWithAnyDirector = 5
}

public enum SignatureType
{
    Signature = 1,
    Thumbprint = 2,
    BiometricStamp = 3
}

public enum SignatureStatus
{
    Active = 1,
    Revoked = 2,
    Expired = 3
}

public enum CorporateLegalForm
{
    Proprietorship = 1,
    Partnership = 2,
    PrivateLimited = 3,
    PublicLimited = 4,
    TrustOrSociety = 5
}

public enum StakeholderRole
{
    Chairman = 1,
    ManagingDirector = 2,
    Director = 3,
    Shareholder = 4,
    BeneficialOwner = 5,
    Signatory = 6
}

public enum CrmDocumentCategory
{
    SmartNid = 1,
    Passport = 2,
    TradeLicense = 3,
    TinCertificate = 4,
    IncorporationCertificate = 5,
    MemorandumArticles = 6,
    BoardResolution = 7,
    WorkPermit = 8,
    TaxReturnAcknowledgementReceipt = 9
}

public enum DocumentExpiryStatus
{
    Valid = 1,
    ExpiringSoon = 2,
    Expired = 3
}

public enum CustomerRiskGrade
{
    Low = 1,
    Medium = 2,
    High = 3
}

public enum SanctionMatchStatus
{
    Clear = 1,
    PotentialMatch = 2,
    ConfirmedMatch = 3,
    FalsePositive = 4
}

public enum SanctionWatchlistType
{
    Unscr1267 = 1,
    Unscr1373 = 2,
    OfacSdn = 3,
    EuSanctions = 4,
    BfiuDomestic = 5
}

public enum IcrrGrade
{
    Excellent = 1,
    Good = 2,
    Marginal = 3,
    Unacceptable = 4
}

public enum OnboardingChannel
{
    BiometricEkyc = 1,
    DigitalApp = 2,
    BranchPhysical = 3,
    AgentBanking = 4
}

public enum CustomerRelationshipType
{
    Nominee = 1,
    Introducer = 2,
    Guarantor = 3,
    Grantor = 4,
    LegalGuardian = 5,
    PowerOfAttorney = 6,
    Director = 7,
    BeneficialOwner = 8,
    SpouseOrCloseAssociate = 9
}

public enum SourceOfFundsType
{
    Salary = 1,
    BusinessIncome = 2,
    ForeignRemittance = 3,
    RentalIncome = 4,
    SaleOfAssets = 5,
    Agriculture = 6,
    InvestmentDividend = 7,
    Other = 8
}

public enum GovtDutyRegistrationType
{
    IncomeTaxTin = 1,
    VatBin = 2,
    AdvanceIncomeTax = 3,
    CustomsExcise = 4
}

public enum EnterpriseScaleType
{
    Startup = 1,
    Micro = 2,
    Small = 3,
    Medium = 4,
    Large = 5
}

public enum BearerRelationshipType
{
    Employee = 1,
    BusinessRepresentative = 2,
    Relative = 3,
    AuthorizedMessenger = 4,
    Other = 5
}

public enum ArtefactStorageMediaType
{
    EncryptedDatabaseBlob = 1,
    OnPremObjectVault = 2,
    ArchiveWormStorage = 3
}

public enum CustomerChangeCategory
{
    ContactInfo = 1,
    Address = 2,
    LifecycleStatus = 3,
    TaxAndDuty = 4,
    ProfessionAndCdd = 5,
    RiskAndCreditGrading = 6
}
