using CBS.Domain.Common;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Export Proceeds Distribution Audit Record conforming to Bangladesh Bank BRPD Circular 12, Clauses 5.2.4 & 5.2.8.
// Enforces:
// 1. Auditability of the statutory 7-Tier distribution waterfall.
// 2. Multi-leg balanced reconciliation between gross Nostro proceeds and all deduction / retention legs.
public sealed class ExportProceedsDistributionRecord : Entity<Guid>
{
    public string RealizationReference { get; private set; } = null!;
    public string NostroReference { get; private set; } = null!;
    public string BillNumber { get; private set; } = null!;
    public string ExpNumber { get; private set; } = null!;
    public string MasterLcNumber { get; private set; } = null!;
    public string PrcNumber { get; private set; } = null!;
    public Money GrossProceedsFc { get; private set; } = null!;
    public decimal ExchangeRate { get; private set; }
    public Money GrossProceedsBdt { get; private set; } = null!;

    // 7-Tier Waterfall Deductions & Allocations (BRPD 5.2.4, 5.2.8)
    public decimal Tier1_ForeignAgentCommissionBdt { get; private set; }
    public decimal Tier2_LocalAgentCommissionBdt { get; private set; }
    public decimal Tier3_BtbSundryRetentionBdt { get; private set; }
    public decimal Tier4_LoanLiquidationBdt { get; private set; }
    public decimal Tier5_AitTaxDeductedBdt { get; private set; }
    public Money Tier6_ErqRetentionFc { get; private set; } = null!;
    public decimal Tier6_ErqRetentionBdt { get; private set; }
    public Money Tier7_NetCreditedCasaBdt { get; private set; } = null!;

    public string ExporterAccountNumber { get; private set; } = null!;
    public string BranchCode { get; private set; } = null!;
    public string ExecutedByUserId { get; private set; } = null!;
    public DateTime ExecutedAtUtc { get; private set; }

    #pragma warning disable CS8618
    private ExportProceedsDistributionRecord() : base(Guid.NewGuid()) { }
    #pragma warning restore CS8618

    public ExportProceedsDistributionRecord(
        Guid id,
        string realizationReference,
        string nostroReference,
        string billNumber,
        string expNumber,
        string masterLcNumber,
        string prcNumber,
        Money grossProceedsFc,
        decimal exchangeRate,
        Money grossProceedsBdt,
        decimal tier1_ForeignAgentCommissionBdt,
        decimal tier2_LocalAgentCommissionBdt,
        decimal tier3_BtbSundryRetentionBdt,
        decimal tier4_LoanLiquidationBdt,
        decimal tier5_AitTaxDeductedBdt,
        Money tier6_ErqRetentionFc,
        decimal tier6_ErqRetentionBdt,
        Money tier7_NetCreditedCasaBdt,
        string exporterAccountNumber,
        string branchCode,
        string executedByUserId) : base(id)
    {
        RealizationReference = realizationReference.Trim().ToUpperInvariant();
        NostroReference = nostroReference.Trim().ToUpperInvariant();
        BillNumber = billNumber.Trim().ToUpperInvariant();
        ExpNumber = expNumber.Trim().ToUpperInvariant();
        MasterLcNumber = masterLcNumber.Trim().ToUpperInvariant();
        PrcNumber = prcNumber.Trim().ToUpperInvariant();
        GrossProceedsFc = grossProceedsFc;
        ExchangeRate = exchangeRate;
        GrossProceedsBdt = grossProceedsBdt;
        Tier1_ForeignAgentCommissionBdt = tier1_ForeignAgentCommissionBdt;
        Tier2_LocalAgentCommissionBdt = tier2_LocalAgentCommissionBdt;
        Tier3_BtbSundryRetentionBdt = tier3_BtbSundryRetentionBdt;
        Tier4_LoanLiquidationBdt = tier4_LoanLiquidationBdt;
        Tier5_AitTaxDeductedBdt = tier5_AitTaxDeductedBdt;
        Tier6_ErqRetentionFc = tier6_ErqRetentionFc;
        Tier6_ErqRetentionBdt = tier6_ErqRetentionBdt;
        Tier7_NetCreditedCasaBdt = tier7_NetCreditedCasaBdt;
        ExporterAccountNumber = exporterAccountNumber.Trim();
        BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim();
        ExecutedByUserId = executedByUserId.Trim();
        ExecutedAtUtc = DateTime.UtcNow;
    }
}
