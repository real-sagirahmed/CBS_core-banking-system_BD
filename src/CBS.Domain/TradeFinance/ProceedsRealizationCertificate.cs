using CBS.Domain.Common;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Proceeds Realization Certificate (PRC) Aggregate Root conforming to Bangladesh Bank BRPD Circular 12, Clauses 5.2.9, 5.2.10.
// Enforces:
// 1. Issuance of statutory PRC upon realization of export bill proceeds (BRPD 5.2.9-i).
// 2. Reporting to Bangladesh Bank indicating PRC value in foreign currency as well as BDT equivalent.
// 3. Strict 6-month (180-day) Cash Subsidy / Export Incentive claim deadline tracking from PRC issuance date (BRPD 5.2.10-i).
// 4. In-code architectural decision lock: Cash subsidy claims submitted after the 6-month statutory window are rejected.
public sealed class ProceedsRealizationCertificate : AggregateRoot<string>
{
    public string PrcNumber => Id;
    public DateTime IssueDate { get; private set; }
    public string ExporterCif { get; private set; } = null!;
    public string ExporterName { get; private set; } = null!;
    public string ErcNumber { get; private set; } = null!;
    public string MasterLcNumber { get; private set; } = null!;
    public string JobNumber { get; private set; } = null!;
    public string ExpNumber { get; private set; } = null!;
    public string BillNumber { get; private set; } = null!;
    public Money RealizedForeignAmount { get; private set; } = null!;
    public decimal AppliedExchangeRate { get; private set; }
    public Money EquivalentBdtAmount { get; private set; } = null!;

    // Deductions breakdown in BDT
    public decimal ForeignAgentCommissionBdt { get; private set; }
    public decimal LocalAgentCommissionBdt { get; private set; }
    public decimal BtbSundryRetentionBdt { get; private set; }
    public decimal LoanLiquidationBdt { get; private set; }
    public decimal AitTaxDeductedBdt { get; private set; }

    // Net Proceeds Distribution
    public Money NetCreditedToErqFcAmount { get; private set; } = null!;
    public Money NetCreditedToCasaBdtAmount { get; private set; } = null!;

    // Statutory Cash Subsidy Claim Tracking (BRPD 5.2.10-i)
    public DateTime CashSubsidyEligibilityDeadline { get; private set; }
    public bool IsCashSubsidyClaimed { get; private set; }
    public DateTime? CashSubsidyClaimedAtUtc { get; private set; }
    public decimal? CashSubsidyClaimAmount { get; private set; }
    public bool TriplicateReportedToBangladeshBank { get; private set; }
    public string BranchCode { get; private set; } = null!;
    public string IssuerUserId { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    #pragma warning disable CS8618
    private ProceedsRealizationCertificate() : base(string.Empty) { }
    #pragma warning restore CS8618

    private ProceedsRealizationCertificate(string prcNumber) : base(prcNumber) { }

    public static ProceedsRealizationCertificate Create(
        string prcNumber,
        DateTime issueDate,
        string exporterCif,
        string exporterName,
        string ercNumber,
        string masterLcNumber,
        string jobNumber,
        string expNumber,
        string billNumber,
        Money realizedForeignAmount,
        decimal appliedExchangeRate,
        Money equivalentBdtAmount,
        decimal foreignAgentCommissionBdt,
        decimal localAgentCommissionBdt,
        decimal btbSundryRetentionBdt,
        decimal loanLiquidationBdt,
        decimal aitTaxDeductedBdt,
        Money netCreditedToErqFcAmount,
        Money netCreditedToCasaBdtAmount,
        string issuerUserId,
        string branchCode = "001")
    {
        if (string.IsNullOrWhiteSpace(prcNumber))
            throw new ArgumentException("PRC Number is required.", nameof(prcNumber));
        if (string.IsNullOrWhiteSpace(exporterCif))
            throw new ArgumentException("Exporter CIF is required.", nameof(exporterCif));
        if (string.IsNullOrWhiteSpace(ercNumber))
            throw new ArgumentException("ERC Number is required.", nameof(ercNumber));
        if (string.IsNullOrWhiteSpace(expNumber))
            throw new ArgumentException("EXP Number is required.", nameof(expNumber));
        if (string.IsNullOrWhiteSpace(billNumber))
            throw new ArgumentException("Bill Number is required.", nameof(billNumber));
        if (appliedExchangeRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(appliedExchangeRate), "Exchange rate must be positive.");
        if (string.IsNullOrWhiteSpace(issuerUserId))
            throw new ArgumentException("Issuer User ID is required.", nameof(issuerUserId));

        // BRPD 5.2.10-i: Client has to raise cash subsidy claim within 6 months from PRC issuance date
        var subsidyDeadline = issueDate.Date.AddDays(180);

        return new ProceedsRealizationCertificate(prcNumber.Trim().ToUpperInvariant())
        {
            IssueDate = issueDate.Date,
            ExporterCif = exporterCif.Trim(),
            ExporterName = exporterName.Trim(),
            ErcNumber = ercNumber.Trim().ToUpperInvariant(),
            MasterLcNumber = masterLcNumber.Trim().ToUpperInvariant(),
            JobNumber = jobNumber.Trim().ToUpperInvariant(),
            ExpNumber = expNumber.Trim().ToUpperInvariant(),
            BillNumber = billNumber.Trim().ToUpperInvariant(),
            RealizedForeignAmount = realizedForeignAmount,
            AppliedExchangeRate = appliedExchangeRate,
            EquivalentBdtAmount = equivalentBdtAmount,
            ForeignAgentCommissionBdt = foreignAgentCommissionBdt,
            LocalAgentCommissionBdt = localAgentCommissionBdt,
            BtbSundryRetentionBdt = btbSundryRetentionBdt,
            LoanLiquidationBdt = loanLiquidationBdt,
            AitTaxDeductedBdt = aitTaxDeductedBdt,
            NetCreditedToErqFcAmount = netCreditedToErqFcAmount,
            NetCreditedToCasaBdtAmount = netCreditedToCasaBdtAmount,
            CashSubsidyEligibilityDeadline = subsidyDeadline,
            IsCashSubsidyClaimed = false,
            TriplicateReportedToBangladeshBank = true,
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim(),
            IssuerUserId = issuerUserId.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Claims cash subsidy / export incentive within the statutory 6-month window (BRPD 5.2.10-i).
    /// </summary>
    public void ClaimCashSubsidy(decimal claimAmount, DateTime claimDate)
    {
        if (IsCashSubsidyClaimed)
            throw new InvalidOperationException($"Cash subsidy for PRC '{PrcNumber}' has already been claimed.");

        if (claimAmount <= 0)
            throw new ArgumentOutOfRangeException(nameof(claimAmount), "Claim amount must be positive.");

        if (claimDate.Date > CashSubsidyEligibilityDeadline)
        {
            throw new InvalidOperationException($"Regulatory Invariant Violation [BRPD 5.2.10-i]: Cash subsidy claim submitted on {claimDate:yyyy-MM-dd} exceeds the statutory 6-month deadline ({CashSubsidyEligibilityDeadline:yyyy-MM-dd}).");
        }

        IsCashSubsidyClaimed = true;
        CashSubsidyClaimedAtUtc = claimDate;
        CashSubsidyClaimAmount = claimAmount;
    }
}
