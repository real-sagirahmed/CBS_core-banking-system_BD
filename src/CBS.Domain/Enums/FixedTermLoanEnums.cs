// ARCHITECTURAL INTENT: Fixed Term Loan Domain Enums
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.2 (Clauses 4.2.1 - 4.2.30).

namespace CBS.Domain.Enums;

/// <summary>
/// Repayment amortization schedule calculation methodology (BRPD 4.2.4, 4.2.16).
/// </summary>
public enum AmortizationScheduleType
{
    /// <summary>
    /// Equated Monthly Installment (equal monthly cash outflow of principal + interest).
    /// </summary>
    EquatedMonthlyInstallment = 1,

    /// <summary>
    /// Equal monthly principal amortization with reducing interest balance.
    /// </summary>
    EquatedPrincipal = 2,

    /// <summary>
    /// Periodic interest servicing with 100% lump-sum principal bullet at maturity.
    /// </summary>
    Bullet = 3,

    /// <summary>
    /// Amortized on an extended tenure with a pre-agreed lump-sum balloon payment at end.
    /// </summary>
    Balloon = 4
}

/// <summary>
/// Treatment of accrued interest during the moratorium/grace period (BRPD 4.2.9-iii, 4.2.16-iv..v).
/// </summary>
public enum MoratoriumInterestTreatment
{
    /// <summary>
    /// Accrued interest during grace period is capitalized into principal at moratorium expiry.
    /// </summary>
    CapitalizeIntoPrincipal = 1,

    /// <summary>
    /// Accrued interest is billed and serviced monthly during the moratorium (no principal amortized).
    /// </summary>
    ServiceMonthly = 2,

    /// <summary>
    /// Simple accrual without monthly billing or capitalization (paid at end).
    /// </summary>
    SimpleAccrualNoCapitalize = 3
}

/// <summary>
/// Lifecycle status of the fixed term loan facility (BRPD 4.2.5, 4.2.11, 4.2.13).
/// </summary>
public enum FixedTermLoanStatus
{
    /// <summary>
    /// Loan proposal created, awaiting CAD checklist vetting and sign-off.
    /// </summary>
    PendingCadVetting = 1,

    /// <summary>
    /// In active moratorium/grace period.
    /// </summary>
    InMoratorium = 2,

    /// <summary>
    /// Active and currently amortizing scheduled installments.
    /// </summary>
    ActiveDisbursed = 3,

    /// <summary>
    /// Part settlement performed with altered schedule.
    /// </summary>
    PartiallySettled = 4,

    /// <summary>
    /// Classified as Non-Performing Loan (SS, DF, BL).
    /// </summary>
    ClassifiedNpa = 5,

    /// <summary>
    /// Fully paid off and closed.
    /// </summary>
    ClosedPayoff = 6
}

/// <summary>
/// Status of an individual installment in the repayment schedule (BRPD 4.2.11, 4.2.16).
/// </summary>
public enum ScheduleItemStatus
{
    Pending = 1,
    Paid = 2,
    PartiallyPaid = 3,
    Overdue = 4
}

/// <summary>
/// Strategy when borrower makes an unscheduled lump-sum part settlement (BRPD 4.2.17).
/// </summary>
public enum PartSettlementStrategy
{
    /// <summary>
    /// Keep current EMI amount, reduce remaining tenure and advance maturity date.
    /// </summary>
    ReduceTenorKeepEmi = 1,

    /// <summary>
    /// Keep maturity date, recalculate lower EMI based on remaining balance and tenor.
    /// </summary>
    ReduceEmiKeepTenor = 2
}

/// <summary>
/// Credit Administration Department (CAD) pre-disbursement verification status (BRPD 4.2.1, 4.2.3, 4.2.7).
/// </summary>
public enum CadChecklistStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}
