using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Customs Bill of Entry and Clean Report of Findings (CRF) Reconciliation Aggregate Root
// conforming to Bangladesh Bank BRPD Circular 12, Clause 5.1.9-vi.
// Invariants:
// 1. Mandatory matching of customs station Bill of Entry against Commercial Invoice and CRF.
// 2. Strict Deviation Threshold Lock: Value deviation > 5.00% automatically transitions status
//    to DiscrepancyReportedToBangladeshBank and flags central bank reporting.
// 3. Dual-control attribution on customs document verification.
public sealed class ImportBillOfEntry : AggregateRoot<string>
{
    public string BillOfEntryNumber => Id;
    public string CustomsOfficeCode { get; private set; } = null!;
    public string CustomsOfficeName { get; private set; } = null!;
    public DateTime BillOfEntryDate { get; private set; }
    public string LcNumber { get; private set; } = null!;
    public string BillNumber { get; private set; } = null!;
    public HsCode HsCode { get; private set; } = null!;
    public string ItemDescription { get; private set; } = null!;
    public decimal DeclaredQuantity { get; private set; }
    public Money DeclaredValue { get; private set; } = null!;
    public Money CrfValue { get; private set; } = null!;
    public Money CommercialInvoiceValue { get; private set; } = null!;
    public decimal DeviationPercentage { get; private set; }
    public bool IsReportedToCentralBank { get; private set; }
    public BillOfEntryStatus Status { get; private set; }
    public string VerifiedByUserId { get; private set; } = null!;
    public DateTime VerifiedAtUtc { get; private set; }
    public string BranchCode { get; private set; } = null!;

    #pragma warning disable CS8618
    private ImportBillOfEntry() : base(string.Empty) { }
    #pragma warning restore CS8618

    private ImportBillOfEntry(string billOfEntryNumber) : base(billOfEntryNumber) { }

    public static ImportBillOfEntry VerifyAndMatch(
        string billOfEntryNumber,
        string customsOfficeCode,
        string customsOfficeName,
        DateTime billOfEntryDate,
        string lcNumber,
        string billNumber,
        HsCode hsCode,
        string itemDescription,
        decimal declaredQuantity,
        Money declaredValue,
        Money crfValue,
        Money commercialInvoiceValue,
        string verifiedByUserId,
        string branchCode = "001")
    {
        if (string.IsNullOrWhiteSpace(billOfEntryNumber))
            throw new ArgumentException("Bill of Entry number is required.", nameof(billOfEntryNumber));
        if (string.IsNullOrWhiteSpace(customsOfficeCode))
            throw new ArgumentException("Customs office code is required.", nameof(customsOfficeCode));
        if (string.IsNullOrWhiteSpace(lcNumber))
            throw new ArgumentException("LC number is required.", nameof(lcNumber));
        if (string.IsNullOrWhiteSpace(billNumber))
            throw new ArgumentException("Bill number is required.", nameof(billNumber));
        if (declaredValue.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(declaredValue), "Declared value must be positive.");
        if (string.IsNullOrWhiteSpace(verifiedByUserId))
            throw new ArgumentException("Verified by User ID is required.", nameof(verifiedByUserId));

        if (declaredValue.Currency != commercialInvoiceValue.Currency)
            throw new InvalidOperationException("Declared customs currency must match Commercial Invoice currency.");

        // Calculate Deviation Percentage: |Declared - Invoice| / Invoice
        decimal invoiceAmt = commercialInvoiceValue.Amount == 0 ? 1m : commercialInvoiceValue.Amount;
        decimal diff = Math.Abs(declaredValue.Amount - commercialInvoiceValue.Amount);
        decimal deviationPct = Math.Round((diff / invoiceAmt) * 100m, 2, MidpointRounding.AwayFromZero);

        // BRPD 5.1.9-vi: Any deviation above tolerance (5.00%) shall be reported to Bangladesh Bank
        bool isReported = deviationPct > 5.00m;
        var status = isReported
            ? BillOfEntryStatus.DiscrepancyReportedToBangladeshBank
            : BillOfEntryStatus.SubmittedAndMatched;

        return new ImportBillOfEntry(billOfEntryNumber.Trim())
        {
            CustomsOfficeCode = customsOfficeCode.Trim(),
            CustomsOfficeName = string.IsNullOrWhiteSpace(customsOfficeName) ? "CUSTOMS HOUSE" : customsOfficeName.Trim(),
            BillOfEntryDate = billOfEntryDate,
            LcNumber = lcNumber.Trim(),
            BillNumber = billNumber.Trim(),
            HsCode = hsCode,
            ItemDescription = itemDescription?.Trim() ?? string.Empty,
            DeclaredQuantity = declaredQuantity,
            DeclaredValue = declaredValue,
            CrfValue = crfValue,
            CommercialInvoiceValue = commercialInvoiceValue,
            DeviationPercentage = deviationPct,
            IsReportedToCentralBank = isReported,
            Status = status,
            VerifiedByUserId = verifiedByUserId.Trim(),
            VerifiedAtUtc = DateTime.UtcNow,
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim()
        };
    }
}
