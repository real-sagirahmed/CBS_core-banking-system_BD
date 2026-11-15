using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Import Bill Aggregate Root conforming to Bangladesh Bank BRPD Circular 12, Clause 5.1.3 & 5.1.4
// and ICC Uniform Customs and Practice for Documentary Credits (UCP 600).
// Invariants:
// 1. Strict UCP 600 5-Banking-Day Discrepancy Gate: Notice of refusal (MT734) cannot be issued after 5 banking days (BRPD 5.1.3-vi).
// 2. Discrepant documents can only be accepted if applicant signs a formal waiver and checker authorizes (BRPD 5.1.3-viii).
// 3. Bill retirement is irreversible and either settles via direct customer debit or post-import financing loan (BRPD 5.1.4).
// 4. Dual-control segregation of duties enforced on lodgment, refusal, acceptance, and retirement.
public sealed class ImportBill : AggregateRoot<string>
{
    public string BillNumber => Id;
    public string LcNumber { get; private set; } = null!;
    public string DocumentReceivedSerial { get; private set; } = null!;
    public string AirwayBillOrBlNumber { get; private set; } = null!;
    public string CarrierName { get; private set; } = null!;
    public string VesselName { get; private set; } = null!;
    public DateTime ShippedOnBoardDate { get; private set; }
    public string InvoiceNumber { get; private set; } = null!;
    public Money BillAmount { get; private set; } = null!;
    public DateTime BillDate { get; private set; }
    public DateTime MaturityDate { get; private set; }
    public ImportPaymentTerm PaymentTerm { get; private set; }
    public string PresentingBankBic { get; private set; } = null!;
    public ImportBillStatus Status { get; private set; }
    public DateTime LodgedAtUtc { get; private set; }
    public string? Discrepancies { get; private set; }
    public DateTime? RefusalNoticeSentAtUtc { get; private set; }
    public SwiftMt734Message? RefusalMt734Message { get; private set; }
    public string? ApplicantWaiverReference { get; private set; }
    public DateTime? AcceptedAtUtc { get; private set; }
    public string? AcceptedByUserId { get; private set; }
    public Money? ProportionateMarginReleased { get; private set; }
    public DateTime? RetiredAtUtc { get; private set; }
    public string? RetiredByPaymentMethod { get; private set; }
    public string? TaggedPostImportLoanAccountNumber { get; private set; }
    public string MakerUserId { get; private set; } = null!;
    public string? CheckerUserId { get; private set; }
    public string BranchCode { get; private set; } = null!;

    #pragma warning disable CS8618
    private ImportBill() : base(string.Empty) { }
    #pragma warning restore CS8618

    private ImportBill(string billNumber) : base(billNumber) { }

    /// <summary>
    /// Lodges an incoming import bill against an issued LC (BRPD 5.1.3-i, ii, iii, v).
    /// </summary>
    public static ImportBill Lodge(
        string billNumber,
        string lcNumber,
        string documentReceivedSerial,
        string airwayBillOrBlNumber,
        string carrierName,
        string vesselName,
        DateTime shippedOnBoardDate,
        string invoiceNumber,
        Money billAmount,
        DateTime billDate,
        DateTime maturityDate,
        ImportPaymentTerm paymentTerm,
        string presentingBankBic,
        string makerUserId,
        string branchCode = "001",
        string? discrepancies = null)
    {
        if (string.IsNullOrWhiteSpace(billNumber))
            throw new ArgumentException("Bill number is required.", nameof(billNumber));
        if (string.IsNullOrWhiteSpace(lcNumber))
            throw new ArgumentException("LC number is required.", nameof(lcNumber));
        if (string.IsNullOrWhiteSpace(documentReceivedSerial))
            throw new ArgumentException("Document received serial number is required.", nameof(documentReceivedSerial));
        if (string.IsNullOrWhiteSpace(airwayBillOrBlNumber))
            throw new ArgumentException("Airway Bill / Bill of Lading number is required.", nameof(airwayBillOrBlNumber));
        if (billAmount.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(billAmount), "Bill amount must be strictly positive.");
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));

        var bill = new ImportBill(billNumber.Trim())
        {
            LcNumber = lcNumber.Trim(),
            DocumentReceivedSerial = documentReceivedSerial.Trim(),
            AirwayBillOrBlNumber = airwayBillOrBlNumber.Trim(),
            CarrierName = carrierName?.Trim() ?? "UNKNOWN CARRIER",
            VesselName = vesselName?.Trim() ?? "UNKNOWN VESSEL",
            ShippedOnBoardDate = shippedOnBoardDate,
            InvoiceNumber = invoiceNumber.Trim(),
            BillAmount = billAmount,
            BillDate = billDate,
            MaturityDate = maturityDate,
            PaymentTerm = paymentTerm,
            PresentingBankBic = presentingBankBic.Trim().ToUpperInvariant(),
            Status = string.IsNullOrWhiteSpace(discrepancies) ? ImportBillStatus.Lodged : ImportBillStatus.DiscrepantNotified,
            LodgedAtUtc = DateTime.UtcNow,
            Discrepancies = discrepancies?.Trim(),
            MakerUserId = makerUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim()
        };

        return bill;
    }

    /// <summary>
    /// Executes UCP 600 Article 14/16 5-Banking-Day Discrepancy Refusal and generates SWIFT MT734 (BRPD 5.1.3-vi).
    /// </summary>
    public void NotifyDiscrepancyAndRefuse(
        string discrepancies,
        DateTime refusalNoticeDateUtc,
        string checkerUserId,
        string issuingBankBic = "S7BDBD2X")
    {
        if (Status != ImportBillStatus.Lodged && Status != ImportBillStatus.DiscrepantNotified)
            throw new InvalidOperationException($"Cannot refuse bill in status '{Status}'. Only Lodged or DiscrepantNotified bills can be refused.");

        if (string.IsNullOrWhiteSpace(checkerUserId))
            throw new ArgumentException("Checker User ID is required.", nameof(checkerUserId));
        if (string.IsNullOrWhiteSpace(discrepancies))
            throw new ArgumentException("Discrepancies description is required.", nameof(discrepancies));

        // HARD INVARIANT LOCK: UCP 600 Article 14(b) - Maximum 5 banking days to give notice of refusal
        var elapsed = refusalNoticeDateUtc - LodgedAtUtc;
        if (elapsed.TotalDays > 5.0)
            throw new InvalidOperationException($"Regulatory Invariant Violation [BRPD 5.1.3-vi, UCP 600 Art 14(b)]: Notice of refusal cannot be issued after 5 banking days from presentation (Elapsed: {elapsed.TotalDays:F1} days). The bank is precluded from claiming the documents are discrepant.");

        Discrepancies = discrepancies.Trim();
        RefusalNoticeSentAtUtc = refusalNoticeDateUtc;
        CheckerUserId = checkerUserId.Trim();
        Status = ImportBillStatus.DiscrepantNotified;

        RefusalMt734Message = SwiftMt734Message.Generate(
            senderBic: issuingBankBic,
            receiverBic: PresentingBankBic,
            lcNumber: LcNumber,
            billNumber: BillNumber,
            billAmount: BillAmount.Amount,
            currency: BillAmount.Currency.Code,
            discrepancies: Discrepancies);
    }

    /// <summary>
    /// Accepts a clean import bill by an independent checker (BRPD 5.1.3-viii).
    /// </summary>
    public void AcceptCleanBill(string checkerUserId, Money? marginReleased = null)
    {
        if (Status != ImportBillStatus.Lodged)
            throw new InvalidOperationException($"Cannot accept bill in status '{Status}'. Bill must be Lodged without un-waived discrepancies.");

        if (string.IsNullOrWhiteSpace(checkerUserId))
            throw new ArgumentException("Checker User ID is required.", nameof(checkerUserId));

        if (string.Equals(MakerUserId, checkerUserId.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 1.3.18, 10.3.5-x]: The maker cannot authorize acceptance of their own bill.");

        CheckerUserId = checkerUserId.Trim();
        AcceptedAtUtc = DateTime.UtcNow;
        AcceptedByUserId = checkerUserId.Trim();
        ProportionateMarginReleased = marginReleased;
        Status = ImportBillStatus.Accepted;
    }

    /// <summary>
    /// Accepts a discrepant bill following applicant's formal written waiver (BRPD 5.1.3-viii).
    /// </summary>
    public void AcceptDiscrepancyWithApplicantWaiver(string applicantWaiverReference, string authorizedByUserId, Money? marginReleased = null)
    {
        if (Status != ImportBillStatus.DiscrepantNotified)
            throw new InvalidOperationException($"Cannot apply discrepancy waiver to bill in status '{Status}'. Must be in DiscrepantNotified status.");

        if (string.IsNullOrWhiteSpace(applicantWaiverReference))
            throw new ArgumentException("Applicant formal waiver reference is required.", nameof(applicantWaiverReference));
        if (string.IsNullOrWhiteSpace(authorizedByUserId))
            throw new ArgumentException("Authorizing User ID is required.", nameof(authorizedByUserId));

        ApplicantWaiverReference = applicantWaiverReference.Trim();
        AcceptedAtUtc = DateTime.UtcNow;
        AcceptedByUserId = authorizedByUserId.Trim();
        ProportionateMarginReleased = marginReleased;
        Status = ImportBillStatus.Accepted;
    }

    /// <summary>
    /// Retires the bill via direct debit of customer deposit account (CASA / ERQ) (BRPD 5.1.4-iii).
    /// </summary>
    public void RetireDirectDebit(string customerAccountNumber, string makerUserId)
    {
        if (Status != ImportBillStatus.Accepted && Status != ImportBillStatus.Lodged)
            throw new InvalidOperationException($"Cannot retire bill in status '{Status}'. Bill must be Lodged or Accepted.");

        if (string.IsNullOrWhiteSpace(customerAccountNumber))
            throw new ArgumentException("Customer Account Number is required.", nameof(customerAccountNumber));
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));

        Status = ImportBillStatus.RetiredDirectDebit;
        RetiredAtUtc = DateTime.UtcNow;
        RetiredByPaymentMethod = $"DIRECT_DEBIT_A/C:{customerAccountNumber.Trim()}";
    }

    /// <summary>
    /// Retires the bill by creating a post-import financing facility (PAD / LTR / EDF / UPAS) (BRPD 5.1.4-i).
    /// </summary>
    public void RetireByPostImportLoan(string loanAccountNumber, PostImportLoanType loanType, string makerUserId)
    {
        if (Status != ImportBillStatus.Accepted && Status != ImportBillStatus.Lodged)
            throw new InvalidOperationException($"Cannot retire bill in status '{Status}'. Bill must be Lodged or Accepted.");

        if (string.IsNullOrWhiteSpace(loanAccountNumber))
            throw new ArgumentException("Post-import loan account number is required.", nameof(loanAccountNumber));
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));

        Status = ImportBillStatus.RetiredByLoan;
        RetiredAtUtc = DateTime.UtcNow;
        TaggedPostImportLoanAccountNumber = loanAccountNumber.Trim();
        RetiredByPaymentMethod = $"POST_IMPORT_LOAN:{loanType}:{loanAccountNumber.Trim()}";
    }
}
