namespace CBS.Domain.Enums;

// ARCHITECTURAL INTENT:
// Enums for Remittance and Centralized Foreign Remittance Centre (CFRC)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Module 2.2 and Module 5 (Trade Service),
// Clauses 5.3.1 through 5.3.5.

#region Legacy Module 2.2 Remittance Enums (Preserved for backward-compatibility)

public enum ForeignRemittanceDirection
{
    Inward = 1,
    Outward = 2
}

public enum ForeignRemittanceType
{
    WageEarnerInward = 1,
    ExportProceedsInward = 2,
    AdvanceTtInward = 3,
    GeneralCommercialInward = 4,
    StudentFileOutward = 5,
    MedicalOutward = 6,
    SoftwareServiceOutward = 7,
    AdvanceTtOutward = 8,
    GeneralCommercialOutward = 9
}

public enum ForeignRemittanceStatus
{
    Draft = 1,
    PendingSanctionScreening = 2,
    HeldForSanctionReview = 3,
    PendingCheckerApproval = 4,
    ApprovedPendingSettlement = 5,
    CreditedToBeneficiary = 6,
    SwiftTransmitted = 7,
    Cancelled = 8,
    Rejected = 9
}

public enum RemittanceChargeParty
{
    OUR = 1,
    BEN = 2,
    SHA = 3
}

public enum GovernmentIncentiveStatus
{
    NotApplicable = 0,
    Calculated = 1,
    DisbursedToBeneficiary = 2,
    ClaimBatched = 3,
    ReimbursedByCentralBank = 4
}

public enum IncentiveClaimBatchStatus
{
    Draft = 1,
    Batched = 2,
    SubmittedToBangladeshBank = 3,
    Reimbursed = 4,
    Rejected = 5
}

#endregion

#region Module 5.3 CFRC Enums (BRPD Circular 12, Clauses 5.3.1 - 5.3.5)

/// <summary>
/// Direction of international foreign remittance (BRPD 5.3.1, 5.3.2, 5.3.4).
/// </summary>
public enum RemittanceDirection
{
    Inward = 1,
    Outward = 2
}

/// <summary>
/// Inflow / outflow transmission channel and trade instrument type (BRPD 5.3.1, 5.3.3).
/// </summary>
public enum RemittanceChannel
{
    SwiftMt103 = 1,
    ExchangeHouseEft = 2,
    ForeignDemandDraft = 3,
    LcyPayOrderAgainstLc = 4,
    SecuredWebTestedKey = 5
}

/// <summary>
/// Operational and governance status in the Centralized Foreign Remittance Centre (CFRC) pipeline (BRPD 5.3.2).
/// </summary>
public enum CfrcRemittanceStatus
{
    ReceivedAtCfrc = 1,
    SanctionPassed = 2,
    SanctionBlocked = 3,
    PendingApproval = 4,
    Approved = 5,
    Dispatched = 6,
    Settled = 7,
    Rejected = 8,
    ReconciledEod = 9,
    Cancelled = 10
}

/// <summary>
/// Regulatory purpose code as per Bangladesh Bank Guidelines for Foreign Exchange Transactions (GFET) (BRPD 5.3.4).
/// </summary>
public enum RemittancePurposeType
{
    TradeExportProceeds = 1,
    TradeImportPayment = 2,
    WageEarnerFamilySupport = 3,
    EducationStudentFile = 4,
    MedicalTreatment = 5,
    RoyaltyTechnicalFee = 6,
    TravelQuota = 7
}

/// <summary>
/// CFRC End-of-Day Nostro mirror reconciliation status (BRPD 5.3.5).
/// </summary>
public enum CfrcReconciliationStatus
{
    Balanced = 1,
    Discrepant = 2,
    PendingInvestigation = 3
}

#endregion
