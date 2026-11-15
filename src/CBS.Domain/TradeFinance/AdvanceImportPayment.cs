using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Advance Remittance Against Import Aggregate Root conforming to Bangladesh Bank
// BRPD Circular 12, Clause 5.1.10.
// Invariants:
// 1. Advance remittances exceeding USD 10,000 without verified Bangladesh Bank approval reference are strictly blocked (BRPD 5.1.10-v).
// 2. Automated 180-day Overdue tracking pending Bill of Entry / Inward Shipping document matching (BRPD 5.1.10-iv, vi).
// 3. Dual-control separation of duty (Maker != Checker).
public sealed class AdvanceImportPayment : AggregateRoot<string>
{
    public string AdvanceReference => Id;
    public Guid ApplicantId { get; private set; }
    public string BeneficiaryName { get; private set; } = null!;
    public string BeneficiaryAddress { get; private set; } = null!;
    public string BeneficiaryCountry { get; private set; } = null!;
    public string BeneficiaryBankBic { get; private set; } = null!;
    public string ProformaInvoiceNumber { get; private set; } = null!;
    public Money RemittanceAmount { get; private set; } = null!;
    public DateTime RemittanceDate { get; private set; }
    public string? BangladeshBankApprovalReference { get; private set; }
    public AdvanceImportPaymentStatus Status { get; private set; }
    public string? TaggedBillOfEntryNumber { get; private set; }
    public DateTime? BillOfEntryTaggedAtUtc { get; private set; }
    public string MakerUserId { get; private set; } = null!;
    public string? CheckerUserId { get; private set; }
    public DateTime? AuthorizedAtUtc { get; private set; }
    public string BranchCode { get; private set; } = null!;

    #pragma warning disable CS8618
    private AdvanceImportPayment() : base(string.Empty) { }
    #pragma warning restore CS8618

    private AdvanceImportPayment(string advanceReference) : base(advanceReference) { }

    public static AdvanceImportPayment Register(
        string advanceReference,
        Guid applicantId,
        string beneficiaryName,
        string beneficiaryAddress,
        string beneficiaryCountry,
        string beneficiaryBankBic,
        string proformaInvoiceNumber,
        Money remittanceAmount,
        DateTime remittanceDate,
        string makerUserId,
        string branchCode = "001",
        string? bbApprovalReference = null)
    {
        if (string.IsNullOrWhiteSpace(advanceReference))
            throw new ArgumentException("Advance payment reference is required.", nameof(advanceReference));
        if (string.IsNullOrWhiteSpace(beneficiaryName))
            throw new ArgumentException("Beneficiary name is required.", nameof(beneficiaryName));
        if (string.IsNullOrWhiteSpace(beneficiaryBankBic))
            throw new ArgumentException("Beneficiary Bank BIC is required.", nameof(beneficiaryBankBic));
        if (string.IsNullOrWhiteSpace(proformaInvoiceNumber))
            throw new ArgumentException("Proforma Invoice number is required.", nameof(proformaInvoiceNumber));
        if (remittanceAmount.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(remittanceAmount), "Remittance amount must be positive.");
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));

        // Regulatory Invariant: Advance payments > USD 10,000 equivalent require central bank approval (BRPD 5.1.10-v)
        // For USD or foreign currency threshold
        if (remittanceAmount.Amount > 10000m && string.IsNullOrWhiteSpace(bbApprovalReference))
        {
            throw new InvalidOperationException(
                $"Regulatory Invariant Violation [BRPD 5.1.10-v]: Advance import remittance of {remittanceAmount.Amount} {remittanceAmount.Currency.Code} exceeds statutory threshold of USD 10,000 without Bangladesh Bank permission reference.");
        }

        return new AdvanceImportPayment(advanceReference.Trim())
        {
            ApplicantId = applicantId,
            BeneficiaryName = beneficiaryName.Trim(),
            BeneficiaryAddress = beneficiaryAddress?.Trim() ?? string.Empty,
            BeneficiaryCountry = beneficiaryCountry.Trim(),
            BeneficiaryBankBic = beneficiaryBankBic.Trim().ToUpperInvariant(),
            ProformaInvoiceNumber = proformaInvoiceNumber.Trim(),
            RemittanceAmount = remittanceAmount,
            RemittanceDate = remittanceDate,
            BangladeshBankApprovalReference = bbApprovalReference?.Trim(),
            Status = AdvanceImportPaymentStatus.Registered,
            MakerUserId = makerUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim()
        };
    }

    public void Authorize(string checkerUserId)
    {
        if (string.IsNullOrWhiteSpace(checkerUserId))
            throw new ArgumentException("Checker User ID is required.", nameof(checkerUserId));

        if (string.Equals(MakerUserId, checkerUserId.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 1.3.18, 10.3.5-x]: Dual-control separation of duty enforced. The maker cannot authorize their own advance remittance.");

        CheckerUserId = checkerUserId.Trim();
        AuthorizedAtUtc = DateTime.UtcNow;
    }

    public void TagBillOfEntry(string billOfEntryNumber)
    {
        if (string.IsNullOrWhiteSpace(billOfEntryNumber))
            throw new ArgumentException("Bill of Entry number is required.", nameof(billOfEntryNumber));

        TaggedBillOfEntryNumber = billOfEntryNumber.Trim();
        BillOfEntryTaggedAtUtc = DateTime.UtcNow;
        Status = AdvanceImportPaymentStatus.SettledByBoe;
    }

    public void EvaluateOverdueStatus(DateTime asOfDate)
    {
        if (Status == AdvanceImportPaymentStatus.SettledByBoe)
            return;

        // BRPD 5.1.10-iv: Goods must be cleared and BOE submitted within 180 days of advance remittance
        var elapsed = asOfDate - RemittanceDate;
        if (elapsed.TotalDays > 180.0)
        {
            Status = AdvanceImportPaymentStatus.OverduePendingBoe;
        }
    }
}
