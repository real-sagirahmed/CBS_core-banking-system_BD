namespace CBS.Domain.Enums;

// ARCHITECTURAL INTENT:
// Enums for Module 5.2 (Export Operations Engine) conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024),
// Module 5 (Trade Service), Clauses 5.2.1 through 5.2.10.

/// <summary>
/// Type of Export Bill as per BRPD 5.2.2 & 5.2.6.
/// </summary>
public enum ExportBillType
{
    /// <summary>
    /// Foreign Documentary Bills Purchased (Negotiation of clean export documents within LC).
    /// </summary>
    FDBP,

    /// <summary>
    /// Foreign Documentary Bills for Collection (Collection of discrepant or un-negotiated export documents).
    /// </summary>
    FDBC,

    /// <summary>
    /// Inland Documentary Bills Purchased (Negotiation of local / deemed export documents under local LC).
    /// </summary>
    IDBP
}

/// <summary>
/// Operational status of an Export Bill throughout its lifecycle (BRPD 5.2.2, 5.2.6, 5.2.10).
/// </summary>
public enum ExportBillStatus
{
    Lodged,
    Negotiated,
    AcceptedByDrawee,
    Discounted,
    Realized,
    Overdue,
    ConvertedToForcedLoan
}

/// <summary>
/// 3-Phase EXP Regulatory Form lifecycle stages as mandated by Bangladesh Bank BRPD 5.2.7.
/// Phase 1: Just after issuance/certification by bank.
/// Phase 2: After exporters submit original docs with EXP and other papers (customs shipment).
/// Phase 3: After proceeds realization.
/// </summary>
public enum ExpPhase
{
    Phase1_Certified,
    Phase2_CustomsEndorsed,
    Phase3_ProceedsRealized
}

/// <summary>
/// Status of Pre-Shipment Export Financing (Packing Credit - PC) facility (BRPD 5.2.3).
/// </summary>
public enum PackingCreditStatus
{
    Active,
    FullySettled,
    Overdue,
    ConvertedToForcedLoan
}

/// <summary>
/// Export Documentary Credit confirmation type (BRPD 5.2.1-vii).
/// </summary>
public enum ExportConfirmationType
{
    None,
    Silent,
    OpenConfirmed
}

/// <summary>
/// Lien status of Master LC / Sales Contract for Back-to-Back (BTB) LC issuance (BRPD 5.2.1-viii, xiv).
/// </summary>
public enum ExportLienStatus
{
    Unpledged,
    LienMarkedForBtb,
    Released
}
