namespace CBS.Domain.Enums;

// ARCHITECTURAL INTENT:
// Enums governing Module 5.1 (Import Trade Finance) in strict alignment with Bangladesh Bank
// BRPD Circular No. 12 (13 May 2024), Module 5, ICC UCP 600, and SWIFT Category 7/2 standards.

/// <summary>
/// Import Payment Terms / Credit Tenor types (BRPD 5.1.1-xix, 5.1.3-xxi).
/// </summary>
public enum ImportPaymentTerm
{
    Sight = 1,
    Usance = 2,
    Deferred = 3,
    Upas = 4 // Usance Payable at Sight (financed/discounted)
}

/// <summary>
/// Lifecycle statuses of an Import Bill lodged against an LC or collection (BRPD 5.1.3, 5.1.4).
/// </summary>
public enum ImportBillStatus
{
    Lodged = 1,
    DiscrepantNotified = 2,
    DiscrepancyAccepted = 3,
    Accepted = 4,
    RetiredDirectDebit = 5,
    RetiredByLoan = 6,
    RejectedAndReturned = 7
}

/// <summary>
/// Discrepancy handling and UCP 600 notice states (BRPD 5.1.3-vi, viii).
/// </summary>
public enum DiscrepancyNoticeType
{
    None = 0,
    Ucp600RefusalMt734 = 1,
    ApplicantWaiverAccepted = 2
}

/// <summary>
/// Post-Import Financing Loan types created to retire import bills (BRPD 5.1.4-i, 5.1.5, 5.1.9-i).
/// </summary>
public enum PostImportLoanType
{
    Pad = 1,  // Payment Against Document (Sight financing)
    Ltr = 2,  // Loan Against Trust Receipt (Usance/Goods release)
    Edf = 3,  // Export Development Fund (BB foreign currency refinance)
    Upas = 4  // UPAS Discounting Loan
}

/// <summary>
/// Status of Post-Import Financing facility (BRPD 5.1.5).
/// </summary>
public enum PostImportLoanStatus
{
    Active = 1,
    Overdue = 2,
    FullyLiquidated = 3
}

/// <summary>
/// Customs Bill of Entry matching status with central bank reporting (BRPD 5.1.9-vi).
/// </summary>
public enum BillOfEntryStatus
{
    PendingSubmission = 1,
    SubmittedAndMatched = 2,
    DiscrepancyReportedToBangladeshBank = 3,
    Overdue120Days = 4
}

/// <summary>
/// Inward Documentary Collection types (BRPD 5.1.11).
/// </summary>
public enum InwardCollectionType
{
    DocumentsAgainstPayment_DP = 1,
    DocumentsAgainstAcceptance_DA = 2
}

/// <summary>
/// Status of Inward Documentary Collection bill (BRPD 5.1.11).
/// </summary>
public enum InwardCollectionStatus
{
    Registered = 1,
    AcceptedByDrawee = 2,
    PaidAndSettled = 3,
    ProtestedRefused = 4
}

/// <summary>
/// Status of Advance Import Remittance (BRPD 5.1.10).
/// </summary>
public enum AdvanceImportPaymentStatus
{
    Registered = 1,
    SettledByBoe = 2,
    OverduePendingBoe = 3
}
