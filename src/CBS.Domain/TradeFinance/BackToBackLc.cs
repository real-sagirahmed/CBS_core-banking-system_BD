using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT: Module 5.5 Enterprise Back-to-Back (BTB) Import Documentary Credit Aggregate Root
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.0 and 5.5.1-i through 5.5.1-xxxviii.
// Enforces:
// 1. Sight vs Usance Tenor Control (BRPD 5.5.1-xvii, xviii, xix): Sight suppresses Usance/Draft Bill tenor (must be 0); Usance requires > 0 tenor days.
// 2. PI -> DC -> MI Linkage & Local/Foreign B2B support (BRPD 5.5.1-ii, iv).
// 3. Customer Facility Limit & High-Risk / AML Blacklist Check (BRPD 5.5.1-xiv, xxvii).
// 4. Standard vs Preferential Charge Tiers + 15% NBR VAT + Cash Margin (BRPD 5.5.1-x, xv, xvi).
// 5. Document Receive Register calculating exact MaturityDate & Discrepancy status (BRPD 5.5.1-xxx, xxxi).
// 6. SG Tagging Notification & Transaction History Remarks / Special Instructions (BRPD 5.5.1-xxii..xxiv, xxxvii).
public sealed class BackToBackLc : AggregateRoot<string>
{
    private static readonly HashSet<string> HighRiskCountries = new(StringComparer.OrdinalIgnoreCase)
    {
        "KP", "IR", "SY", "MM", "YE", "KY", "VG"
    };

    private readonly List<BackToBackDocumentReceipt> _documentReceipts = [];
    private readonly List<BackToBackHistoryEntry> _historyEntries = [];

    public string B2bLcNumber => Id;
    public string MasterLcNumber { get; private set; } = null!;
    public bool IsLocalBackToBack { get; private set; }
    public string ProformaInvoiceNumber { get; private set; } = null!;
    public DateOnly ProformaInvoiceDate { get; private set; }
    public string? MerchantInvoiceNumber { get; private set; }
    public string? BuyerSellerInfo { get; private set; }

    public string SupplierBeneficiaryName { get; private set; } = null!;
    public string SupplierBeneficiaryCountry { get; private set; } = null!;
    public string AdvisingBankBic { get; private set; } = null!;
    public string AdvisingBankName { get; private set; } = null!;
    public string? AdviseThroughBankBic { get; private set; }

    public string LcafNumber { get; private set; } = null!;
    public string ImpFormNumber { get; private set; } = null!;
    public string? InsuranceCoverNoteNumber { get; private set; }
    public string? InsuranceCompanyName { get; private set; }
    public bool RequiresPsi { get; private set; }
    public string? PsiCompanyName { get; private set; }

    public string PortOfLoading { get; private set; } = null!;
    public string PortOfDischarge { get; private set; } = null!;
    public bool PartialShipmentAllowed { get; private set; }
    public bool TransshipmentAllowed { get; private set; }
    public Incoterm Incoterm { get; private set; }
    public string ConfirmationInstruction { get; private set; } = null!;
    public string PaymentInstruction { get; private set; } = null!;

    public B2bTenorType TenorType { get; private set; }
    public int UsanceDays { get; private set; }
    public int DraftBillTenorDays { get; private set; }
    public decimal TolerancePercentage { get; private set; }

    public Money Amount { get; private set; } = null!;
    public Money CashMarginAmount { get; private set; } = null!;
    public decimal? CustomerFacilityLimit { get; private set; }
    public B2bChargeTier ChargeTier { get; private set; }
    public decimal CommissionAmount { get; private set; }
    public decimal VatAmount { get; private set; }
    public decimal ServiceBuyingCommissionAmount { get; private set; }
    public string? DiscountClause { get; private set; }
    public string? BbApprovalReference { get; private set; }

    public DateOnly IssueDate { get; private set; }
    public DateOnly ShipmentDate { get; private set; }
    public DateOnly ExpiryDate { get; private set; }
    public string GoodsDescription { get; private set; } = null!;
    public string HsCode { get; private set; } = null!;
    public string StandardClausesText { get; private set; } = null!;
    public string? SpecialInstructions { get; private set; }
    public string? SwiftMt700Text { get; private set; }
    public BackToBackLcStatus Status { get; private set; }

    public string? OperativeAccountNumber { get; private set; }
    public string BranchCode { get; private set; } = null!;
    public string MakerUserId { get; private set; } = null!;
    public string? IssuanceVoucherNumber { get; private set; }
    public string? ClosureVoucherNumber { get; private set; }
    public DateTime IssuedAtUtc { get; private set; }
    public DateTime? ClosedAtUtc { get; private set; }

    public IReadOnlyCollection<BackToBackDocumentReceipt> DocumentReceipts => _documentReceipts.AsReadOnly();
    public IReadOnlyCollection<BackToBackHistoryEntry> HistoryEntries => _historyEntries.AsReadOnly();

    #pragma warning disable CS8618
    private BackToBackLc() : base(string.Empty) { }
    #pragma warning restore CS8618

    private BackToBackLc(string b2bLcNumber) : base(b2bLcNumber) { }

    public static BackToBackLc CreateAndIssue(
        string b2bLcNumber,
        string masterLcNumber,
        bool isLocalBackToBack,
        string proformaInvoiceNumber,
        DateOnly proformaInvoiceDate,
        string? merchantInvoiceNumber,
        string? buyerSellerInfo,
        string supplierBeneficiaryName,
        string supplierBeneficiaryCountry,
        string advisingBankBic,
        string advisingBankName,
        string? adviseThroughBankBic,
        string lcafNumber,
        string impFormNumber,
        string? insuranceCoverNoteNumber,
        string? insuranceCompanyName,
        bool requiresPsi,
        string? psiCompanyName,
        string portOfLoading,
        string portOfDischarge,
        bool partialShipmentAllowed,
        bool transshipmentAllowed,
        Incoterm incoterm,
        string confirmationInstruction,
        string paymentInstruction,
        B2bTenorType tenorType,
        int usanceDays,
        int draftBillTenorDays,
        decimal tolerancePercentage,
        Money amount,
        Money cashMarginAmount,
        decimal? customerFacilityLimit,
        B2bChargeTier chargeTier,
        decimal serviceBuyingCommissionAmount,
        string? discountClause,
        string? bbApprovalReference,
        DateOnly issueDate,
        DateOnly shipmentDate,
        DateOnly expiryDate,
        string goodsDescription,
        string hsCode,
        string standardClausesText,
        string? specialInstructions,
        string? operativeAccountNumber,
        string branchCode,
        string makerUserId,
        string? issuanceVoucherNumber = null)
    {
        if (string.IsNullOrWhiteSpace(b2bLcNumber))
            throw new ArgumentException("B2B LC Number is required.", nameof(b2bLcNumber));
        if (string.IsNullOrWhiteSpace(masterLcNumber))
            throw new ArgumentException("Master LC Number is required.", nameof(masterLcNumber));
        ArgumentNullException.ThrowIfNull(amount);
        ArgumentNullException.ThrowIfNull(cashMarginAmount);

        if (amount.Amount <= 0m)
            throw new InvariantViolationException("InvalidB2bAmountInvariant", "BRPD 5.5.1", "B2B LC amount must be strictly positive.");

        if (cashMarginAmount.Amount < 0m || cashMarginAmount.Amount > amount.Amount)
            throw new InvariantViolationException("InvalidB2bCashMarginInvariant", "BRPD 5.5.1-x", "Cash margin must be between 0 and B2B LC amount.");

        // 1. AML & High-Risk Country Check (BRPD 5.5.1-xxvii)
        string normalizedCountry = string.IsNullOrWhiteSpace(supplierBeneficiaryCountry) ? "CN" : supplierBeneficiaryCountry.Trim().ToUpperInvariant();
        if (HighRiskCountries.Contains(normalizedCountry))
        {
            throw new InvariantViolationException(
                "HighRiskCountryAmlBlockInvariant",
                "BRPD Circular 12/2024 (5.5.1-xxvii, 5.0)",
                $"B2B LC issuance blocked: supplier country '{normalizedCountry}' is flagged under high-risk/AML blacklist.");
        }

        // 2. Customer Facility Limit Control (BRPD 5.5.1-xiv)
        if (customerFacilityLimit.HasValue && amount.Amount > customerFacilityLimit.Value)
        {
            throw new InvariantViolationException(
                "CustomerB2bFacilityLimitExceededInvariant",
                "BRPD Circular 12/2024 (5.5.1-xiv)",
                $"B2B LC amount ({amount.Amount}) exceeds customer approved BTB facility limit ({customerFacilityLimit.Value}).");
        }

        // 3. Sight vs Usance Tenor Control (BRPD 5.5.1-xvii, xviii, xix)
        if (tenorType == B2bTenorType.Sight)
        {
            if (usanceDays != 0 || draftBillTenorDays != 0)
            {
                throw new InvariantViolationException(
                    "SightLcTenorSuppressionInvariant",
                    "BRPD Circular 12/2024 (5.5.1-xvii)",
                    "Sight B2B LC must have 0 UsanceDays and 0 DraftBillTenorDays.");
            }
        }
        else
        {
            if (usanceDays <= 0)
            {
                throw new InvariantViolationException(
                    "UsanceLcTenorRequiredInvariant",
                    "BRPD Circular 12/2024 (5.5.1-xviii, xix)",
                    "Usance B2B LC requires strictly positive UsanceDays.");
            }
        }

        if (shipmentDate > expiryDate)
            throw new InvariantViolationException("B2bShipmentAfterExpiryInvariant", "BRPD 5.5.1-xxxiii", "B2B shipment date cannot exceed expiry date.");

        if (requiresPsi && string.IsNullOrWhiteSpace(psiCompanyName))
            throw new InvariantViolationException("MissingPsiCompanyInvariant", "BRPD 5.5.1-viii, xxxii", "Pre-shipment inspection (PSI) requires selecting an approved PSI company.");

        // 4. Standard vs Preferential Charge Calculation + 15% VAT (BRPD 5.5.1-xv, xvi)
        decimal rate = chargeTier == B2bChargeTier.Preferential ? 0.0015m : 0.0025m; // 0.15% vs 0.25%
        decimal commission = Math.Max(1500m, Math.Round(amount.Amount * rate, 2, MidpointRounding.AwayFromZero));
        decimal vat = Math.Round(commission * 0.15m, 2, MidpointRounding.AwayFromZero);

        string normalizedB2b = b2bLcNumber.Trim().ToUpperInvariant();
        string normalizedMaster = masterLcNumber.Trim().ToUpperInvariant();
        string resolvedAdvBic = string.IsNullOrWhiteSpace(advisingBankBic) ? "BKCHCNBJ" : advisingBankBic.Trim().ToUpperInvariant();

        var b2b = new BackToBackLc(normalizedB2b)
        {
            MasterLcNumber = normalizedMaster,
            IsLocalBackToBack = isLocalBackToBack,
            ProformaInvoiceNumber = string.IsNullOrWhiteSpace(proformaInvoiceNumber) ? $"PI-{normalizedB2b}" : proformaInvoiceNumber.Trim().ToUpperInvariant(),
            ProformaInvoiceDate = proformaInvoiceDate == default ? issueDate : proformaInvoiceDate,
            MerchantInvoiceNumber = merchantInvoiceNumber?.Trim().ToUpperInvariant(),
            BuyerSellerInfo = buyerSellerInfo?.Trim(),
            SupplierBeneficiaryName = string.IsNullOrWhiteSpace(supplierBeneficiaryName) ? "OVERSEAS SUPPLIER" : supplierBeneficiaryName.Trim(),
            SupplierBeneficiaryCountry = normalizedCountry,
            AdvisingBankBic = resolvedAdvBic,
            AdvisingBankName = string.IsNullOrWhiteSpace(advisingBankName) ? "CORRESPONDENT BANK" : advisingBankName.Trim(),
            AdviseThroughBankBic = adviseThroughBankBic?.Trim().ToUpperInvariant(),
            LcafNumber = string.IsNullOrWhiteSpace(lcafNumber) ? $"LCAF-{normalizedB2b}" : lcafNumber.Trim().ToUpperInvariant(),
            ImpFormNumber = string.IsNullOrWhiteSpace(impFormNumber) ? $"IMP-{normalizedB2b}" : impFormNumber.Trim().ToUpperInvariant(),
            InsuranceCoverNoteNumber = insuranceCoverNoteNumber?.Trim().ToUpperInvariant(),
            InsuranceCompanyName = insuranceCompanyName?.Trim(),
            RequiresPsi = requiresPsi,
            PsiCompanyName = psiCompanyName?.Trim(),
            PortOfLoading = string.IsNullOrWhiteSpace(portOfLoading) ? "SHANGHAI" : portOfLoading.Trim().ToUpperInvariant(),
            PortOfDischarge = string.IsNullOrWhiteSpace(portOfDischarge) ? "CHATTOGRAM" : portOfDischarge.Trim().ToUpperInvariant(),
            PartialShipmentAllowed = partialShipmentAllowed,
            TransshipmentAllowed = transshipmentAllowed,
            Incoterm = incoterm,
            ConfirmationInstruction = string.IsNullOrWhiteSpace(confirmationInstruction) ? "WITHOUT" : confirmationInstruction.Trim().ToUpperInvariant(),
            PaymentInstruction = string.IsNullOrWhiteSpace(paymentInstruction) ? (tenorType == B2bTenorType.Sight ? "AT SIGHT" : $"AT {usanceDays} DAYS USANCE") : paymentInstruction.Trim().ToUpperInvariant(),
            TenorType = tenorType,
            UsanceDays = usanceDays,
            DraftBillTenorDays = tenorType == B2bTenorType.Sight ? 0 : (draftBillTenorDays > 0 ? draftBillTenorDays : usanceDays),
            TolerancePercentage = tolerancePercentage,
            Amount = amount,
            CashMarginAmount = cashMarginAmount,
            CustomerFacilityLimit = customerFacilityLimit,
            ChargeTier = chargeTier,
            CommissionAmount = commission,
            VatAmount = vat,
            ServiceBuyingCommissionAmount = serviceBuyingCommissionAmount,
            DiscountClause = discountClause?.Trim(),
            BbApprovalReference = bbApprovalReference?.Trim(),
            IssueDate = issueDate,
            ShipmentDate = shipmentDate,
            ExpiryDate = expiryDate,
            GoodsDescription = string.IsNullOrWhiteSpace(goodsDescription) ? "RAW MATERIALS FOR EXPORT" : goodsDescription.Trim(),
            HsCode = string.IsNullOrWhiteSpace(hsCode) ? "5205.12" : hsCode.Trim(),
            StandardClausesText = standardClausesText ?? string.Empty,
            SpecialInstructions = specialInstructions?.Trim(),
            Status = BackToBackLcStatus.Issued,
            OperativeAccountNumber = operativeAccountNumber?.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "0101" : branchCode.Trim(),
            MakerUserId = string.IsNullOrWhiteSpace(makerUserId) ? "MAKER01" : makerUserId.Trim(),
            IssuanceVoucherNumber = issuanceVoucherNumber?.Trim().ToUpperInvariant(),
            IssuedAtUtc = DateTime.UtcNow
        };

        b2b.SwiftMt700Text = b2b.BuildSwiftMt700Payload();
        b2b._historyEntries.Add(new BackToBackHistoryEntry(
            id: Guid.NewGuid(),
            b2bLcNumber: normalizedB2b,
            eventType: "BTB_ISSUED",
            remarks: $"Back-to-Back LC {normalizedB2b} issued against Master LC {normalizedMaster} ({tenorType}, {amount.Amount} {amount.Currency.Code}).",
            specialInstruction: b2b.SpecialInstructions,
            linkedSgNumber: null,
            actorUserId: b2b.MakerUserId));

        return b2b;
    }

    public void AttachIssuanceVoucher(string voucherNumber)
    {
        if (!string.IsNullOrWhiteSpace(voucherNumber))
        {
            IssuanceVoucherNumber = voucherNumber.Trim().ToUpperInvariant();
        }
    }

    /// <summary>
    /// Registers arrival of trade documents under Document Receive Register,
    /// calculating exact MaturityDate and recording Discrepancies (BRPD 5.5.1-xxx, xxxi).
    /// </summary>
    public BackToBackDocumentReceipt RegisterDocumentReceipt(
        string documentRefNumber,
        DateOnly documentReceivedDate,
        DateOnly? acceptanceDate,
        decimal billAmount,
        bool isDiscrepant,
        string? discrepancyDetails,
        string? remarks,
        string officerUserId)
    {
        if (string.IsNullOrWhiteSpace(documentRefNumber))
            throw new ArgumentException("Document reference number is required.", nameof(documentRefNumber));
        if (billAmount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(billAmount), "Bill amount must be positive.");
        if (Status == BackToBackLcStatus.Retired || Status == BackToBackLcStatus.Cancelled)
            throw new InvariantViolationException("InvalidB2bStatusForDocumentReceiptInvariant", "BRPD 5.5.1-xxx", $"Cannot lodge documents on B2B LC '{Id}' in status '{Status}'.");

        if (isDiscrepant && string.IsNullOrWhiteSpace(discrepancyDetails))
            throw new InvariantViolationException("MissingDiscrepancyDetailsInvariant", "BRPD 5.5.1-xxxi", "Discrepant documents require explicit discrepancy details.");

        var maturityAnchor = acceptanceDate ?? documentReceivedDate;
        var maturityDate = TenorType == B2bTenorType.Sight
            ? maturityAnchor
            : maturityAnchor.AddDays(UsanceDays);

        var docStatus = isDiscrepant
            ? B2bDocumentStatus.Discrepant
            : (acceptanceDate.HasValue ? B2bDocumentStatus.AcceptedForPayment : B2bDocumentStatus.ReceivedClean);

        var receipt = new BackToBackDocumentReceipt(
            id: Guid.NewGuid(),
            b2bLcNumber: Id,
            documentRefNumber: documentRefNumber.Trim().ToUpperInvariant(),
            documentReceivedDate: documentReceivedDate,
            acceptanceDate: acceptanceDate,
            maturityDate: maturityDate,
            billAmount: billAmount,
            status: docStatus,
            discrepancyDetails: discrepancyDetails?.Trim(),
            remarks: remarks?.Trim(),
            recordedByUserId: officerUserId.Trim());

        _documentReceipts.Add(receipt);
        Status = acceptanceDate.HasValue && !isDiscrepant
            ? BackToBackLcStatus.Accepted
            : BackToBackLcStatus.DocumentsReceived;

        _historyEntries.Add(new BackToBackHistoryEntry(
            id: Guid.NewGuid(),
            b2bLcNumber: Id,
            eventType: isDiscrepant ? "DOC_RECEIVED_DISCREPANT" : "DOC_RECEIVED_CLEAN",
            remarks: $"Document {receipt.DocumentRefNumber} received ({billAmount} {Amount.Currency.Code}). Maturity calculated: {maturityDate:yyyy-MM-dd}. {remarks}".Trim(),
            specialInstruction: discrepancyDetails,
            linkedSgNumber: null,
            actorUserId: officerUserId.Trim()));

        return receipt;
    }

    /// <summary>
    /// Tags Shipping Guarantee against Back-to-Back LC and logs notification entry (BRPD 5.5.1-xxxvii).
    /// </summary>
    public void TagShippingGuarantee(string sgNumber, string remarks, string officerUserId)
    {
        if (string.IsNullOrWhiteSpace(sgNumber))
            throw new ArgumentException("Shipping Guarantee number is required.", nameof(sgNumber));

        _historyEntries.Add(new BackToBackHistoryEntry(
            id: Guid.NewGuid(),
            b2bLcNumber: Id,
            eventType: "SG_TAGGED_NOTIFICATION",
            remarks: $"NOTIFICATION: Shipping Guarantee '{sgNumber.Trim().ToUpperInvariant()}' tagged to B2B LC '{Id}' (Master LC '{MasterLcNumber}'). {remarks}".Trim(),
            specialInstruction: null,
            linkedSgNumber: sgNumber.Trim().ToUpperInvariant(),
            actorUserId: officerUserId.Trim()));
    }

    public void AddHistoryRemark(string remarks, string? specialInstruction, string officerUserId)
    {
        if (string.IsNullOrWhiteSpace(remarks))
            throw new ArgumentException("Remarks are required.", nameof(remarks));

        if (!string.IsNullOrWhiteSpace(specialInstruction))
        {
            SpecialInstructions = specialInstruction.Trim();
        }

        _historyEntries.Add(new BackToBackHistoryEntry(
            id: Guid.NewGuid(),
            b2bLcNumber: Id,
            eventType: "OFFICER_REMARK",
            remarks: remarks.Trim(),
            specialInstruction: specialInstruction?.Trim(),
            linkedSgNumber: null,
            actorUserId: officerUserId.Trim()));
    }

    public void ReassignMasterLc(string newMasterLcNumber, string officerUserId)
    {
        string oldMaster = MasterLcNumber;
        MasterLcNumber = newMasterLcNumber.Trim().ToUpperInvariant();
        _historyEntries.Add(new BackToBackHistoryEntry(
            id: Guid.NewGuid(),
            b2bLcNumber: Id,
            eventType: "MLC_TO_RLC_REASSIGNED",
            remarks: $"Master LC lien transferred from '{oldMaster}' to Replaced LC '{MasterLcNumber}'.",
            specialInstruction: null,
            linkedSgNumber: null,
            actorUserId: officerUserId.Trim()));
    }

    public void RetireOrCancel(bool isCancellation, string reason, string officerUserId, string? closureVoucherNumber = null)
    {
        if (Status == BackToBackLcStatus.Retired || Status == BackToBackLcStatus.Cancelled)
            throw new InvalidOperationException($"B2B LC '{Id}' is already in terminal state '{Status}'.");

        Status = isCancellation ? BackToBackLcStatus.Cancelled : BackToBackLcStatus.Retired;
        ClosureVoucherNumber = closureVoucherNumber?.Trim().ToUpperInvariant();
        ClosedAtUtc = DateTime.UtcNow;

        _historyEntries.Add(new BackToBackHistoryEntry(
            id: Guid.NewGuid(),
            b2bLcNumber: Id,
            eventType: isCancellation ? "BTB_CANCELLED" : "BTB_RETIRED",
            remarks: string.IsNullOrWhiteSpace(reason) ? $"B2B LC transitioned to {Status}." : reason.Trim(),
            specialInstruction: null,
            linkedSgNumber: null,
            actorUserId: officerUserId.Trim()));
    }

    private string BuildSwiftMt700Payload()
    {
        return
$@"{{1:F01S7BDBD2XAXXX0000000000}}{{2:I700{AdvisingBankBic}XXXXN}}{{4:
:27:1/1
:40A:{(TenorType == B2bTenorType.Sight ? "IRREVOCABLE" : "IRREVOCABLE USANCE")}
:20:{Id}
:31C:{IssueDate:yyMMdd}
:31D:{ExpiryDate:yyMMdd}BANGLADESH
:32B:{Amount.Currency.Code}{Amount.Amount:F2}
:41D:{AdvisingBankBic} BY {(TenorType == B2bTenorType.Sight ? "PAYMENT" : "ACCEPTANCE")}
:42C:{(TenorType == B2bTenorType.Sight ? "AT SIGHT" : $"{DraftBillTenorDays} DAYS")}
:43P:{(PartialShipmentAllowed ? "ALLOWED" : "PROHIBITED")}
:43T:{(TransshipmentAllowed ? "ALLOWED" : "PROHIBITED")}
:44E:{PortOfLoading}
:44F:{PortOfDischarge}
:44C:{ShipmentDate:yyMMdd}
:45A:{GoodsDescription} (HS {HsCode}, {Incoterm}, MASTER LC {MasterLcNumber})
:47A:{StandardClausesText}
:49:{ConfirmationInstruction}
-}}";
    }
}
