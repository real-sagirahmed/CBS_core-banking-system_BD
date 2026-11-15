using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Pre-Shipment Export Financing (Packing Credit - PC) Aggregate Root conforming to Bangladesh Bank BRPD Circular 12, Clause 5.2.3.
// Enforces:
// 1. Mandatory tagging to Master Export LC / Sales Contract / Purchase Order with active lien (BRPD 5.2.3-ii).
// 2. Statutory tenor cannot exceed 180 days from disbursement date (BRPD 5.2.3).
// 3. Daily interest accrual on outstanding product.
// 4. In-code architectural decision lock: If export proceeds are not realized upon maturity, system converts outstanding debt into a Forced Loan (BRPD 5.2.3-v).
public sealed class PackingCreditFacility : AggregateRoot<AccountNumber>
{
    public AccountNumber AccountNumber => Id;
    public string BranchCode { get; private set; } = null!;
    public string MasterLcNumber { get; private set; } = null!;
    public string JobNumber { get; private set; } = null!;
    public string ExpNumber { get; private set; } = null!;
    public string ExporterCif { get; private set; } = null!;
    public Guid ExporterCustomerId { get; private set; }
    public Money SanctionLimit { get; private set; } = null!;
    public Money DisbursedAmount { get; private set; } = null!;
    public Money OutstandingPrincipal { get; private set; } = null!;
    public Money AccruedInterest { get; private set; } = null!;
    public decimal InterestRate { get; private set; }
    public decimal PenalRate { get; private set; }
    public DateTime BookingDate { get; private set; }
    public int TenorDays { get; private set; }
    public DateTime MaturityDate { get; private set; }
    public PackingCreditStatus Status { get; private set; }
    public DateTime? FullySettledAtUtc { get; private set; }
    public string? ForcedLoanAccountNumber { get; private set; }
    public string MakerUserId { get; private set; } = null!;
    public string? CheckerUserId { get; private set; }
    public DateTime? AuthorizedAtUtc { get; private set; }

    #pragma warning disable CS8618
    private PackingCreditFacility() : base(AccountNumber.From("0101523000013")) { }
    #pragma warning restore CS8618

    private PackingCreditFacility(AccountNumber accountNumber) : base(accountNumber) { }

    public static PackingCreditFacility Book(
        AccountNumber accountNumber,
        string branchCode,
        string masterLcNumber,
        string jobNumber,
        string expNumber,
        string exporterCif,
        Guid exporterCustomerId,
        Money sanctionLimit,
        decimal interestRate,
        decimal penalRate,
        DateTime bookingDate,
        int tenorDays,
        string makerUserId)
    {
        ArgumentNullException.ThrowIfNull(accountNumber, nameof(accountNumber));
        if (string.IsNullOrWhiteSpace(masterLcNumber))
            throw new ArgumentException("Master LC Number is required for Packing Credit lien.", nameof(masterLcNumber));
        if (string.IsNullOrWhiteSpace(jobNumber))
            throw new ArgumentException("Job Number is required (BRPD 5.2.3-ii).", nameof(jobNumber));
        if (string.IsNullOrWhiteSpace(expNumber))
            throw new ArgumentException("EXP Number is required.", nameof(expNumber));
        if (sanctionLimit.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(sanctionLimit), "Sanction limit must be positive.");
        if (tenorDays <= 0 || tenorDays > 180)
            throw new ArgumentOutOfRangeException(nameof(tenorDays), "Regulatory Invariant Violation [BRPD 5.2.3]: Packing Credit tenor cannot exceed 180 days.");
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));

        return new PackingCreditFacility(accountNumber)
        {
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim(),
            MasterLcNumber = masterLcNumber.Trim().ToUpperInvariant(),
            JobNumber = jobNumber.Trim().ToUpperInvariant(),
            ExpNumber = expNumber.Trim().ToUpperInvariant(),
            ExporterCif = exporterCif.Trim(),
            ExporterCustomerId = exporterCustomerId,
            SanctionLimit = sanctionLimit,
            DisbursedAmount = Money.Zero(sanctionLimit.Currency),
            OutstandingPrincipal = Money.Zero(sanctionLimit.Currency),
            AccruedInterest = Money.Zero(sanctionLimit.Currency),
            InterestRate = interestRate,
            PenalRate = penalRate,
            BookingDate = bookingDate.Date,
            TenorDays = tenorDays,
            MaturityDate = bookingDate.Date.AddDays(tenorDays),
            Status = PackingCreditStatus.Active,
            MakerUserId = makerUserId.Trim()
        };
    }

    public void Authorize(string checkerUserId)
    {
        if (string.IsNullOrWhiteSpace(checkerUserId))
            throw new ArgumentException("Checker User ID is required.", nameof(checkerUserId));
        if (string.Equals(MakerUserId, checkerUserId.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Maker cannot act as Checker to authorize Packing Credit facility.");

        CheckerUserId = checkerUserId.Trim();
        AuthorizedAtUtc = DateTime.UtcNow;
    }

    /// <summary>
    /// Disburses packing credit loan funds against pre-shipment expenses (BRPD 5.2.3-i).
    /// </summary>
    public void Disburse(Money amount)
    {
        if (Status != PackingCreditStatus.Active)
            throw new InvalidOperationException($"Cannot disburse against Packing Credit in status '{Status}'. Must be Active.");

        if (amount.Currency != SanctionLimit.Currency)
            throw new InvalidOperationException("Disbursement currency must match sanction currency.");

        var newDisbursed = DisbursedAmount.Amount + amount.Amount;
        if (newDisbursed > SanctionLimit.Amount)
            throw new InvalidOperationException($"Disbursement ({newDisbursed}) exceeds sanction limit ({SanctionLimit.Amount}).");

        DisbursedAmount = new Money(newDisbursed, SanctionLimit.Currency);
        OutstandingPrincipal = new Money(OutstandingPrincipal.Amount + amount.Amount, SanctionLimit.Currency);
    }

    /// <summary>
    /// Accrues daily interest on outstanding principal.
    /// </summary>
    public void AccrueDailyInterest(DateTime asOfDate)
    {
        if (Status != PackingCreditStatus.Active && Status != PackingCreditStatus.Overdue)
            return;

        if (OutstandingPrincipal.Amount <= 0)
            return;

        decimal effectiveRate = asOfDate.Date > MaturityDate ? (InterestRate + PenalRate) : InterestRate;
        decimal dailyInterest = Math.Round(OutstandingPrincipal.Amount * (effectiveRate / 100m) / 365m, 2, MidpointRounding.AwayFromZero);

        AccruedInterest = new Money(AccruedInterest.Amount + dailyInterest, SanctionLimit.Currency);

        if (asOfDate.Date > MaturityDate && Status == PackingCreditStatus.Active)
        {
            Status = PackingCreditStatus.Overdue;
        }
    }

    /// <summary>
    /// Liquidates Packing Credit debt from realized export proceeds (BRPD 5.2.4-ii).
    /// </summary>
    public (Money principalSettled, Money interestSettled) LiquidateFromProceeds(Money totalPayment)
    {
        if (totalPayment.Currency != SanctionLimit.Currency)
            throw new InvalidOperationException("Payment currency must match loan currency.");

        decimal remainingPay = totalPayment.Amount;

        // Settle accrued interest first
        decimal interestSettled = Math.Min(remainingPay, AccruedInterest.Amount);
        AccruedInterest = new Money(AccruedInterest.Amount - interestSettled, SanctionLimit.Currency);
        remainingPay -= interestSettled;

        // Settle principal
        decimal principalSettled = Math.Min(remainingPay, OutstandingPrincipal.Amount);
        OutstandingPrincipal = new Money(OutstandingPrincipal.Amount - principalSettled, SanctionLimit.Currency);

        if (OutstandingPrincipal.Amount == 0m)
        {
            Status = PackingCreditStatus.FullySettled;
            FullySettledAtUtc = DateTime.UtcNow;
        }

        return (new Money(principalSettled, SanctionLimit.Currency), new Money(interestSettled, SanctionLimit.Currency));
    }

    /// <summary>
    /// Converts overdue Packing Credit into Forced Loan upon maturity default (BRPD 5.2.3-v).
    /// </summary>
    public void ConvertToForcedLoan(string forcedLoanAccount, string makerUserId)
    {
        if (Status == PackingCreditStatus.FullySettled)
            throw new InvalidOperationException("Cannot convert fully settled facility to forced loan.");

        if (string.IsNullOrWhiteSpace(forcedLoanAccount))
            throw new ArgumentException("Forced loan account number is required.", nameof(forcedLoanAccount));

        ForcedLoanAccountNumber = forcedLoanAccount.Trim();
        Status = PackingCreditStatus.ConvertedToForcedLoan;
    }
}
