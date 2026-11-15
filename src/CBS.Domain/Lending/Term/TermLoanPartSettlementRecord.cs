// ARCHITECTURAL INTENT: Fixed Term Loan Part-Settlement Restructuring Entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clause 4.2.17.
// Governs unscheduled principal prepayments: (A) Tenor Reduction (Keep EMI) vs (B) EMI Reduction (Keep Tenor).

using System;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Lending.Term;

public class TermLoanPartSettlementRecord : Entity<Guid>
{
    public AccountNumber LoanAccountNumber { get; private set; }
    public DateOnly SettlementDate { get; private set; }
    public Money PrepaymentAmount { get; private set; }
    public Money PrepaymentFee { get; private set; }
    public PartSettlementStrategy Strategy { get; private set; }

    public Money PreviousEmi { get; private set; }
    public Money NewEmi { get; private set; }
    public int PreviousRemainingTenor { get; private set; }
    public int NewRemainingTenor { get; private set; }
    public DateOnly PreviousMaturityDate { get; private set; }
    public DateOnly NewMaturityDate { get; private set; }

    public string ProcessedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

#pragma warning disable CS8618
    protected TermLoanPartSettlementRecord() : base(Guid.NewGuid()) { }
#pragma warning restore CS8618

    public TermLoanPartSettlementRecord(
        Guid id,
        AccountNumber loanAccountNumber,
        DateOnly settlementDate,
        Money prepaymentAmount,
        Money prepaymentFee,
        PartSettlementStrategy strategy,
        Money previousEmi,
        Money newEmi,
        int previousRemainingTenor,
        int newRemainingTenor,
        DateOnly previousMaturityDate,
        DateOnly newMaturityDate,
        string processedByUserId) : base(id == Guid.Empty ? Guid.NewGuid() : id)
    {
        LoanAccountNumber = loanAccountNumber ?? throw new ArgumentNullException(nameof(loanAccountNumber));
        PrepaymentAmount = prepaymentAmount ?? throw new ArgumentNullException(nameof(prepaymentAmount));
        PrepaymentFee = prepaymentFee ?? throw new ArgumentNullException(nameof(prepaymentFee));
        PreviousEmi = previousEmi ?? throw new ArgumentNullException(nameof(previousEmi));
        NewEmi = newEmi ?? throw new ArgumentNullException(nameof(newEmi));

        if (string.IsNullOrWhiteSpace(processedByUserId))
            throw new ArgumentException("Processing user ID is required.", nameof(processedByUserId));

        if (prepaymentAmount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidPrepaymentAmountInvariant",
                "BRPD 4.2.17",
                "Part-settlement prepayment amount must be strictly positive.");
        }

        SettlementDate = settlementDate;
        Strategy = strategy;
        PreviousRemainingTenor = previousRemainingTenor;
        NewRemainingTenor = newRemainingTenor;
        PreviousMaturityDate = previousMaturityDate;
        NewMaturityDate = newMaturityDate;
        ProcessedByUserId = processedByUserId.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }
}
