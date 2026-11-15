// ARCHITECTURAL INTENT: Quard Financing Domain Enums
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.3 (Clauses 4.3.1 - 4.3.13)
// and Central Bank Shariah Guidelines for Islamic Banking.

namespace CBS.Domain.Enums;

public enum QuardLoanType
{
    QTDR = 1, // Quard against Term Deposit Receipt (Mudaraba TDR / FDR lien)
    QHG = 2,  // Quard House Building / General (Real estate mortgage)
    QPF = 3,  // Quard against Provident Fund
    QBF = 4,  // Quard against Benevolent Fund
    QACA = 5  // Quard Against Current Account (Al-Wadiah Overdraft)
}

public enum QuardFacilityStatus
{
    Approved = 1,
    Active = 2,
    InArrears = 3,
    Impaired = 4,
    PaidOff = 5,
    Closed = 6
}

public enum QuardPartSettlementOption
{
    ReduceTenorKeepInstallment = 1,
    ReduceInstallmentKeepTenor = 2
}

public enum QuardScheduleItemStatus
{
    Pending = 1,
    Paid = 2,
    PartiallyPaid = 3,
    Overdue = 4
}
