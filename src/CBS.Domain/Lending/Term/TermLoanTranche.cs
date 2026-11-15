// ARCHITECTURAL INTENT: Fixed Term Loan Progressive Tranche Disbursement Entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clauses 4.2.7-iii, 4.2.21.
// Supports phase-by-phase disbursement up to approved credit limit.

using System;
using CBS.Domain.Common;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Lending.Term;

public class TermLoanTranche : Entity<Guid>
{
    public AccountNumber LoanAccountNumber { get; private set; }
    public int TrancheNumber { get; private set; }
    public Money Amount { get; private set; }
    public DateOnly DisbursedDate { get; private set; }
    public string DisbursedByUserId { get; private set; }
    public string? Remarks { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

#pragma warning disable CS8618
    protected TermLoanTranche() : base(Guid.NewGuid()) { }
#pragma warning restore CS8618

    public TermLoanTranche(
        Guid id,
        AccountNumber loanAccountNumber,
        int trancheNumber,
        Money amount,
        DateOnly disbursedDate,
        string disbursedByUserId,
        string? remarks = null) : base(id == Guid.Empty ? Guid.NewGuid() : id)
    {
        LoanAccountNumber = loanAccountNumber ?? throw new ArgumentNullException(nameof(loanAccountNumber));
        Amount = amount ?? throw new ArgumentNullException(nameof(amount));
        if (string.IsNullOrWhiteSpace(disbursedByUserId))
            throw new ArgumentException("Disbursing officer User ID is required.", nameof(disbursedByUserId));

        if (amount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidTrancheAmountInvariant",
                "BRPD 4.2.7",
                "Tranche disbursement amount must be strictly positive.");
        }

        TrancheNumber = trancheNumber;
        DisbursedDate = disbursedDate;
        DisbursedByUserId = disbursedByUserId.Trim();
        Remarks = remarks?.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }
}
