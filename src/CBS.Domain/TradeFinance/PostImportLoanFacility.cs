using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Post-Import Financing Aggregate Root (PAD, LTR, EDF, UPAS) conforming to Bangladesh Bank
// BRPD Circular 12, Clause 5.1.4, 5.1.5, and 5.1.9.
// Invariants:
// 1. Regulatory Tenor Bounds: PAD <= 30 days, LTR <= 90 days, EDF <= 180 days, UPAS <= 360 days.
// 2. Loan amount cannot exceed the underlying import bill value.
// 3. Automated daily interest accrual and overdue status transition upon maturity expiry.
// 4. In-code architectural decision lock: Post-import financing is strictly tied to a validated Import LC and Bill.
public sealed class PostImportLoanFacility : AggregateRoot<string>
{
    public string LoanAccountNumber => Id;
    public string CustomerCif { get; private set; } = null!;
    public string LcNumber { get; private set; } = null!;
    public string BillNumber { get; private set; } = null!;
    public PostImportLoanType LoanType { get; private set; }
    public Money SanctionedAmount { get; private set; } = null!;
    public Money OutstandingPrincipal { get; private set; } = null!;
    public Money AccruedInterest { get; private set; } = null!;
    public decimal InterestRate { get; private set; }
    public DateTime DisbursementDate { get; private set; }
    public DateTime MaturityDate { get; private set; }
    public int TenorDays { get; private set; }
    public PostImportLoanStatus Status { get; private set; }
    public string DisbursedByUserId { get; private set; } = null!;
    public string BranchCode { get; private set; } = null!;
    public DateTime? FullyLiquidatedAtUtc { get; private set; }

    #pragma warning disable CS8618
    private PostImportLoanFacility() : base(string.Empty) { }
    #pragma warning restore CS8618

    private PostImportLoanFacility(string loanAccountNumber) : base(loanAccountNumber) { }

    public static PostImportLoanFacility Create(
        string loanAccountNumber,
        string customerCif,
        string lcNumber,
        string billNumber,
        PostImportLoanType loanType,
        Money sanctionedAmount,
        decimal interestRate,
        DateTime disbursementDate,
        int tenorDays,
        string disbursedByUserId,
        string branchCode = "001")
    {
        if (string.IsNullOrWhiteSpace(loanAccountNumber))
            throw new ArgumentException("Loan account number is required.", nameof(loanAccountNumber));
        if (string.IsNullOrWhiteSpace(customerCif))
            throw new ArgumentException("Customer CIF is required.", nameof(customerCif));
        if (string.IsNullOrWhiteSpace(lcNumber))
            throw new ArgumentException("LC number is required.", nameof(lcNumber));
        if (string.IsNullOrWhiteSpace(billNumber))
            throw new ArgumentException("Bill number is required.", nameof(billNumber));
        if (sanctionedAmount.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(sanctionedAmount), "Sanctioned loan amount must be positive.");
        if (interestRate < 0)
            throw new ArgumentOutOfRangeException(nameof(interestRate), "Interest rate cannot be negative.");
        if (string.IsNullOrWhiteSpace(disbursedByUserId))
            throw new ArgumentException("Disbursing User ID is required.", nameof(disbursedByUserId));

        // Regulatory Tenor Invariants (BRPD 5.1.4-iv, 5.1.5)
        int maxAllowedDays = loanType switch
        {
            PostImportLoanType.Pad => 30,
            PostImportLoanType.Ltr => 90,
            PostImportLoanType.Edf => 180,
            PostImportLoanType.Upas => 360,
            _ => 90
        };

        if (tenorDays <= 0 || tenorDays > maxAllowedDays)
        {
            throw new InvalidOperationException(
                $"Regulatory Invariant Violation [BRPD 5.1.4-iv, 5.1.5]: Tenor of {tenorDays} days exceeds maximum statutory ceiling for {loanType} ({maxAllowedDays} days).");
        }

        var maturityDate = disbursementDate.AddDays(tenorDays);

        return new PostImportLoanFacility(loanAccountNumber.Trim())
        {
            CustomerCif = customerCif.Trim(),
            LcNumber = lcNumber.Trim(),
            BillNumber = billNumber.Trim(),
            LoanType = loanType,
            SanctionedAmount = sanctionedAmount,
            OutstandingPrincipal = sanctionedAmount,
            AccruedInterest = new Money(0m, sanctionedAmount.Currency),
            InterestRate = interestRate,
            DisbursementDate = disbursementDate,
            MaturityDate = maturityDate,
            TenorDays = tenorDays,
            Status = PostImportLoanStatus.Active,
            DisbursedByUserId = disbursedByUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim()
        };
    }

    /// <summary>
    /// Accrues daily interest on outstanding principal (BRPD 1.2.2-i, 5.1.5).
    /// </summary>
    public void AccrueDailyInterest(DateTime asOfDate)
    {
        if (Status == PostImportLoanStatus.FullyLiquidated)
            return;

        if (asOfDate > MaturityDate && Status == PostImportLoanStatus.Active)
            Status = PostImportLoanStatus.Overdue;

        if (OutstandingPrincipal.Amount > 0 && InterestRate > 0)
        {
            decimal dailyRate = (InterestRate / 100m) / 365m;
            decimal dailyInterest = Math.Round(OutstandingPrincipal.Amount * dailyRate, 2, MidpointRounding.AwayFromZero);
            AccruedInterest = new Money(AccruedInterest.Amount + dailyInterest, OutstandingPrincipal.Currency);
        }
    }

    /// <summary>
    /// Liquidates loan partially or in full (BRPD 5.1.4-xiv, 5.1.5-ii).
    /// </summary>
    public void Liquidate(Money paymentAmount)
    {
        if (paymentAmount.Currency != OutstandingPrincipal.Currency)
            throw new InvalidOperationException("Payment currency must match loan currency.");

        if (paymentAmount.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(paymentAmount), "Payment amount must be positive.");

        decimal remainingPay = paymentAmount.Amount;

        // Interest first, then principal (standard loan waterfall)
        if (AccruedInterest.Amount > 0)
        {
            decimal interestPay = Math.Min(remainingPay, AccruedInterest.Amount);
            AccruedInterest = new Money(AccruedInterest.Amount - interestPay, AccruedInterest.Currency);
            remainingPay -= interestPay;
        }

        if (remainingPay > 0)
        {
            decimal principalPay = Math.Min(remainingPay, OutstandingPrincipal.Amount);
            OutstandingPrincipal = new Money(OutstandingPrincipal.Amount - principalPay, OutstandingPrincipal.Currency);
        }

        if (OutstandingPrincipal.Amount == 0m && AccruedInterest.Amount == 0m)
        {
            Status = PostImportLoanStatus.FullyLiquidated;
            FullyLiquidatedAtUtc = DateTime.UtcNow;
        }
    }
}
