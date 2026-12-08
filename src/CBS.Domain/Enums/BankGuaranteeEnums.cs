namespace CBS.Domain.Enums;

// ARCHITECTURAL INTENT: Enums governing Bank Guarantees (Module 5.4, Clauses 5.4.1-i through 5.4.1-xiv) and
// Multi-Channel Reconciliation Aging & Provisioning (Module 1.4) conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024).
public enum GuaranteeType
{
    BidBond_Tender = 1,
    PerformanceBond = 2,
    AdvancePaymentGuarantee = 3,
    FinancialGuarantee = 4,
    CustomsGuarantee = 5,
    RetentionMoneyGuarantee = 6,
    ShippingIndemnityGuarantee = 7,
    CounterGuaranteeBacked = 8
}

public enum BankGuaranteeStatus
{
    Draft = 0,
    Issued = 1,
    Amended = 2,
    ClaimInvoked = 3,
    LiquidatedClaimPaid = 4,
    CancelledReleased = 5,
    Expired = 6,
    PendingApproval = 7,
    SanctionBlocked = 8,
    PartiallyEncashed = 9
}

public enum GuaranteeExpiryType
{
    FixedDate = 1,
    OpenEndedWithClaimPeriod = 2,
    CounterGuaranteeExpiry = 3
}

/// <summary>
/// Documentary custody mode for BG amendment and cancellation (BRPD 5.4.1-ii, 5.4.1-iii).
/// </summary>
public enum GuaranteeDocumentMode
{
    WithOriginalReturn = 1,
    WithoutOriginalReturn = 2,
    ByMemo = 3
}

/// <summary>
/// Domicile classification for Applicant and Beneficiary (BRPD 5.4.1-vi, 5.4.1-vii).
/// </summary>
public enum GuaranteePartyDomicile
{
    Local = 1,
    Foreign = 2
}

/// <summary>
/// Account source for BG commission & 15% VAT realization (BRPD 5.4.1-x).
/// </summary>
public enum CommissionSettlementSource
{
    OperativeAccount = 1,
    NostroAccount = 2
}

/// <summary>
/// Commission accounting mode: upfront vs periodic accrual passing (BRPD 5.4.1-xi).
/// </summary>
public enum CommissionRealizationMode
{
    OneTimeUpfront = 1,
    MonthlyAccrual = 2,
    QuarterlyAccrual = 3
}

/// <summary>
/// Cash margin ledger action classification (BRPD 5.4.1-xii).
/// </summary>
public enum GuaranteeMarginActionType
{
    InitialHold = 1,
    Increase = 2,
    Decrease = 3,
    AppropriatedOnClaim = 4,
    ReleasedOnClosure = 5
}

public enum ReconciliationAgingBucket
{
    Days0To30 = 1,      // 0% Statutory provision
    Days31To60 = 2,     // 10% Statutory provision
    Days61To90 = 3,     // 25% Statutory provision
    Days91To180 = 4,    // 50% Statutory provision
    Over180Days = 5     // 100% Statutory provision
}
