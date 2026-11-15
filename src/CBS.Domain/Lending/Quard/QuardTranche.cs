// ARCHITECTURAL INTENT: Quard Financing Progressive Tranche Disbursement Entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clause 4.3.2.
// Supports full or partial tranche disbursements up to the approved Quard sanction limit.

using System;
using CBS.Domain.Common;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Lending.Quard;

public class QuardTranche : Entity<Guid>
{
    public AccountNumber LoanAccountNumber { get; private set; }
    public int TrancheNumber { get; private set; }
    public Money Amount { get; private set; }
    public DateOnly DisbursedDate { get; private set; }
    public string DisbursedByUserId { get; private set; }
    public string DisbursedToAccountNumber { get; private set; }
    public string? Remarks { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

#pragma warning disable CS8618
    protected QuardTranche() : base(Guid.NewGuid()) { }
#pragma warning restore CS8618

    public QuardTranche(
        Guid id,
        AccountNumber loanAccountNumber,
        int trancheNumber,
        Money amount,
        DateOnly disbursedDate,
        string disbursedByUserId,
        string disbursedToAccountNumber,
        string? remarks = null) : base(id == Guid.Empty ? Guid.NewGuid() : id)
    {
        LoanAccountNumber = loanAccountNumber ?? throw new ArgumentNullException(nameof(loanAccountNumber));
        Amount = amount ?? throw new ArgumentNullException(nameof(amount));
        if (string.IsNullOrWhiteSpace(disbursedByUserId))
            throw new ArgumentException("Disbursing officer User ID is required.", nameof(disbursedByUserId));
        if (string.IsNullOrWhiteSpace(disbursedToAccountNumber))
            throw new ArgumentException("Disbursed beneficiary Account Number is required.", nameof(disbursedToAccountNumber));

        if (amount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidQuardTrancheAmountInvariant",
                "BRPD 4.3.2",
                "Quard tranche disbursement amount must be strictly positive.");
        }

        TrancheNumber = trancheNumber;
        DisbursedDate = disbursedDate;
        DisbursedByUserId = disbursedByUserId.Trim();
        DisbursedToAccountNumber = disbursedToAccountNumber.Trim();
        Remarks = remarks?.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }
}
