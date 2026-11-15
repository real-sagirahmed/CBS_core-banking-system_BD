using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Export Bill Aggregate Root conforming to Bangladesh Bank BRPD Circular 12, Clauses 5.2.2, 5.2.6, 5.2.10.
// Enforces:
// 1. Negotiation of clean bills under LC terms (FDBP) with haircut margin holding.
// 2. Collection of discrepant bills (FDBC) and Inland Bill Purchased (IDBP) for deemed exports.
// 3. Post-acceptance export bill discounting (BRPD 5.2.2-vii).
// 4. Statutory 120-day realization deadline; conversion to forced loan upon maturity default (BRPD 5.2.3-v, 5.2.10).
public sealed class ExportBill : AggregateRoot<string>
{
    public string BillNumber => Id;
    public ExportBillType BillType { get; private set; }
    public string MasterLcNumber { get; private set; } = null!;
    public string JobNumber { get; private set; } = null!;
    public string ExpNumber { get; private set; } = null!;
    public Guid ExporterCustomerId { get; private set; }
    public string ExporterCif { get; private set; } = null!;
    public Money BillAmount { get; private set; } = null!;
    public Money PurchaseAmount { get; private set; } = null!;
    public Money MarginHeld { get; private set; } = null!;
    public DateTime ShippedOnBoardDate { get; private set; }
    public string InvoiceNumber { get; private set; } = null!;
    public DateTime InvoiceDate { get; private set; }
    public string AirwayOrBlNumber { get; private set; } = null!;
    public string CarrierName { get; private set; } = null!;
    public string VesselName { get; private set; } = null!;
    public int DocumentsCount { get; private set; }
    public int TenorDays { get; private set; }
    public DateTime MaturityDate { get; private set; }
    public string DraweeBankBic { get; private set; } = null!;
    public string DraweeBankName { get; private set; } = null!;
    public ExportBillStatus Status { get; private set; }
    public Money RealizedAmount { get; private set; } = null!;
    public DateTime? RealizedAtUtc { get; private set; }
    public DateTime? AcceptedAtUtc { get; private set; }
    public DateTime? DiscountedAtUtc { get; private set; }
    public decimal? DiscountRateAnnual { get; private set; }
    public string? ForcedLoanAccountNumber { get; private set; }
    public string BranchCode { get; private set; } = null!;
    public string MakerUserId { get; private set; } = null!;
    public DateTime LodgedAtUtc { get; private set; }

    #pragma warning disable CS8618
    private ExportBill() : base(string.Empty) { }
    #pragma warning restore CS8618

    private ExportBill(string billNumber) : base(billNumber) { }

    public static ExportBill Lodge(
        string billNumber,
        ExportBillType billType,
        string masterLcNumber,
        string jobNumber,
        string expNumber,
        Guid exporterCustomerId,
        string exporterCif,
        Money billAmount,
        DateTime shippedOnBoardDate,
        string invoiceNumber,
        DateTime invoiceDate,
        string airwayOrBlNumber,
        string carrierName,
        string vesselName,
        int documentsCount,
        int tenorDays,
        DateTime maturityDate,
        string draweeBankBic,
        string draweeBankName,
        string makerUserId,
        string branchCode = "001")
    {
        if (string.IsNullOrWhiteSpace(billNumber))
            throw new ArgumentException("Export Bill Number is required.", nameof(billNumber));
        if (string.IsNullOrWhiteSpace(masterLcNumber))
            throw new ArgumentException("Master LC Number is required.", nameof(masterLcNumber));
        if (string.IsNullOrWhiteSpace(jobNumber))
            throw new ArgumentException("Job Number is required.", nameof(jobNumber));
        if (string.IsNullOrWhiteSpace(expNumber))
            throw new ArgumentException("EXP Number is required.", nameof(expNumber));
        if (billAmount.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(billAmount), "Bill amount must be positive.");
        if (documentsCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(documentsCount), "Document count must be greater than zero (BRPD 5.2.2-xviii).");
        if (string.IsNullOrWhiteSpace(airwayOrBlNumber))
            throw new ArgumentException("Airway Bill or BL Number is required.", nameof(airwayOrBlNumber));
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));

        return new ExportBill(billNumber.Trim().ToUpperInvariant())
        {
            BillType = billType,
            MasterLcNumber = masterLcNumber.Trim().ToUpperInvariant(),
            JobNumber = jobNumber.Trim().ToUpperInvariant(),
            ExpNumber = expNumber.Trim().ToUpperInvariant(),
            ExporterCustomerId = exporterCustomerId,
            ExporterCif = exporterCif.Trim(),
            BillAmount = billAmount,
            PurchaseAmount = Money.Zero(billAmount.Currency),
            MarginHeld = Money.Zero(billAmount.Currency),
            ShippedOnBoardDate = shippedOnBoardDate.Date,
            InvoiceNumber = invoiceNumber.Trim(),
            InvoiceDate = invoiceDate.Date,
            AirwayOrBlNumber = airwayOrBlNumber.Trim().ToUpperInvariant(),
            CarrierName = carrierName.Trim(),
            VesselName = vesselName.Trim(),
            DocumentsCount = documentsCount,
            TenorDays = Math.Max(0, tenorDays),
            MaturityDate = maturityDate.Date,
            DraweeBankBic = draweeBankBic.Trim().ToUpperInvariant(),
            DraweeBankName = draweeBankName.Trim(),
            Status = ExportBillStatus.Lodged,
            RealizedAmount = Money.Zero(billAmount.Currency),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim(),
            MakerUserId = makerUserId.Trim(),
            LodgedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Negotiates clean export bill under LC terms (FDBP) with haircut margin (BRPD 5.2.2-vi, xiv).
    /// </summary>
    public void NegotiateFdbp(decimal purchasePercentage, decimal marginPercentage, string makerUserId)
    {
        if (Status != ExportBillStatus.Lodged)
            throw new InvalidOperationException($"Cannot negotiate Export Bill in status '{Status}'. Must be Lodged.");

        if (BillType != ExportBillType.FDBP && BillType != ExportBillType.IDBP)
            throw new InvalidOperationException($"Only FDBP and IDBP bills can be negotiated. Current type: {BillType}");

        if (purchasePercentage <= 0 || purchasePercentage > 100)
            throw new ArgumentOutOfRangeException(nameof(purchasePercentage), "Purchase percentage must be between 1% and 100%.");

        decimal purchaseAmt = Math.Round(BillAmount.Amount * (purchasePercentage / 100m), 2, MidpointRounding.AwayFromZero);
        decimal marginAmt = Math.Max(0m, BillAmount.Amount - purchaseAmt);

        PurchaseAmount = new Money(purchaseAmt, BillAmount.Currency);
        MarginHeld = new Money(marginAmt, BillAmount.Currency);
        Status = ExportBillStatus.Negotiated;
    }

    /// <summary>
    /// Records drawee / issuing bank acceptance for usance export bills (BRPD 5.2.2-viii).
    /// </summary>
    public void RecordDraweeAcceptance(DateTime acceptanceDate)
    {
        if (Status != ExportBillStatus.Lodged && Status != ExportBillStatus.Negotiated)
            throw new InvalidOperationException($"Cannot accept Export Bill in status '{Status}'.");

        AcceptedAtUtc = acceptanceDate;
        Status = ExportBillStatus.AcceptedByDrawee;
    }

    /// <summary>
    /// Discounts export bill post-acceptance (BRPD 5.2.2-vii).
    /// </summary>
    public void DiscountAfterAcceptance(decimal annualDiscountRate, DateTime discountDate)
    {
        if (Status != ExportBillStatus.AcceptedByDrawee)
            throw new InvalidOperationException($"Cannot discount Export Bill in status '{Status}'. Bill must be accepted by drawee.");

        if (annualDiscountRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(annualDiscountRate), "Discount rate must be positive.");

        DiscountRateAnnual = annualDiscountRate;
        DiscountedAtUtc = discountDate;
        Status = ExportBillStatus.Discounted;
    }

    /// <summary>
    /// Records realization of export proceeds received through Nostro settlement (BRPD 5.2.4, 5.2.8).
    /// </summary>
    public void RecordRealization(Money receivedAmount)
    {
        if (Status == ExportBillStatus.Realized)
            throw new InvalidOperationException("Export Bill proceeds are already realized.");

        if (receivedAmount.Currency != BillAmount.Currency)
            throw new InvalidOperationException("Realization currency must match bill currency.");

        RealizedAmount = receivedAmount;
        RealizedAtUtc = DateTime.UtcNow;
        Status = ExportBillStatus.Realized;
    }

    /// <summary>
    /// Converts unpaid overdue bill into Forced Loan (BRPD 5.2.3-v).
    /// </summary>
    public void ConvertToForcedLoan(string forcedLoanAccount, string makerUserId)
    {
        if (Status == ExportBillStatus.Realized)
            throw new InvalidOperationException("Cannot convert realized bill to forced loan.");

        if (string.IsNullOrWhiteSpace(forcedLoanAccount))
            throw new ArgumentException("Forced loan account number is required.", nameof(forcedLoanAccount));

        ForcedLoanAccountNumber = forcedLoanAccount.Trim();
        Status = ExportBillStatus.ConvertedToForcedLoan;
    }

    /// <summary>
    /// Evaluates overdue status based on statutory 120-day realization window from shipment date (BRPD 5.2.10).
    /// </summary>
    public bool EvaluateOverdue(DateTime asOfDate)
    {
        if (Status == ExportBillStatus.Realized || Status == ExportBillStatus.ConvertedToForcedLoan)
            return false;

        var deadline = ShippedOnBoardDate.Date.AddDays(120);
        if (asOfDate.Date > deadline)
        {
            Status = ExportBillStatus.Overdue;
            return true;
        }

        return false;
    }
}
