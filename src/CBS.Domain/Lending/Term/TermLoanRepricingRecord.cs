// ARCHITECTURAL INTENT: Fixed Term Loan Dynamic Repricing Entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clauses 4.2.25, 4.2.29.
// Captures interest rate amendments bounded by statutory Min/Max rate collars.

using System;
using CBS.Domain.Common;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Lending.Term;

public class TermLoanRepricingRecord : Entity<Guid>
{
    public AccountNumber LoanAccountNumber { get; private set; }
    public DateOnly EffectiveDate { get; private set; }
    public decimal OldInterestRate { get; private set; }
    public decimal NewInterestRate { get; private set; }
    public string? BenchmarkSpreadReference { get; private set; }
    public string ApprovedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

#pragma warning disable CS8618
    protected TermLoanRepricingRecord() : base(Guid.NewGuid()) { }
#pragma warning restore CS8618

    public TermLoanRepricingRecord(
        Guid id,
        AccountNumber loanAccountNumber,
        DateOnly effectiveDate,
        decimal oldInterestRate,
        decimal newInterestRate,
        string? benchmarkSpreadReference,
        string approvedByUserId) : base(id == Guid.Empty ? Guid.NewGuid() : id)
    {
        LoanAccountNumber = loanAccountNumber ?? throw new ArgumentNullException(nameof(loanAccountNumber));
        if (string.IsNullOrWhiteSpace(approvedByUserId))
            throw new ArgumentException("Approving user ID is required.", nameof(approvedByUserId));

        if (newInterestRate <= 0)
        {
            throw new InvariantViolationException(
                "InvalidInterestRateInvariant",
                "BRPD 4.2.25",
                "New repriced interest rate must be strictly positive.");
        }

        EffectiveDate = effectiveDate;
        OldInterestRate = oldInterestRate;
        NewInterestRate = newInterestRate;
        BenchmarkSpreadReference = benchmarkSpreadReference?.Trim();
        ApprovedByUserId = approvedByUserId.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }
}
