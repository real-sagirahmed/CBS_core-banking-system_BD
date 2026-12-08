using CBS.Domain.Enums;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT: Immutable child audit records for Module 5.4 Bank Guarantee lifecycle
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.4.1-ii, xi, xii.

public sealed class BankGuaranteeAmendmentRecord
{
    public Guid Id { get; private set; }
    public Guid BankGuaranteeId { get; private set; }
    public int AmendmentSequence { get; private set; }
    public GuaranteeDocumentMode DocumentMode { get; private set; }
    public decimal PreviousAmountBdt { get; private set; }
    public decimal NewAmountBdt { get; private set; }
    public DateOnly PreviousExpiryDate { get; private set; }
    public DateOnly NewExpiryDate { get; private set; }
    public decimal AdditionalCommissionBdt { get; private set; }
    public decimal AdditionalVatBdt { get; private set; }
    public string ApprovalReference { get; private set; } = null!;
    public string? DischargeMemoReference { get; private set; }
    public string MakerUserId { get; private set; } = null!;
    public string CheckerUserId { get; private set; } = null!;
    public string? VoucherNumber { get; private set; }
    public DateTime AmendedAtUtc { get; private set; }

    #pragma warning disable CS8618
    private BankGuaranteeAmendmentRecord() { }
    #pragma warning restore CS8618

    internal BankGuaranteeAmendmentRecord(
        Guid id,
        Guid bankGuaranteeId,
        int amendmentSequence,
        GuaranteeDocumentMode documentMode,
        decimal previousAmountBdt,
        decimal newAmountBdt,
        DateOnly previousExpiryDate,
        DateOnly newExpiryDate,
        decimal additionalCommissionBdt,
        decimal additionalVatBdt,
        string approvalReference,
        string? dischargeMemoReference,
        string makerUserId,
        string checkerUserId,
        string? voucherNumber)
    {
        Id = id;
        BankGuaranteeId = bankGuaranteeId;
        AmendmentSequence = amendmentSequence;
        DocumentMode = documentMode;
        PreviousAmountBdt = previousAmountBdt;
        NewAmountBdt = newAmountBdt;
        PreviousExpiryDate = previousExpiryDate;
        NewExpiryDate = newExpiryDate;
        AdditionalCommissionBdt = additionalCommissionBdt;
        AdditionalVatBdt = additionalVatBdt;
        ApprovalReference = approvalReference;
        DischargeMemoReference = dischargeMemoReference;
        MakerUserId = makerUserId;
        CheckerUserId = checkerUserId;
        VoucherNumber = voucherNumber;
        AmendedAtUtc = DateTime.UtcNow;
    }

    internal void SetVoucherNumber(string voucherNumber)
    {
        VoucherNumber = voucherNumber.Trim().ToUpperInvariant();
    }
}

public sealed class BankGuaranteeCommissionAccrualItem
{
    public Guid Id { get; private set; }
    public Guid BankGuaranteeId { get; private set; }
    public int PeriodNumber { get; private set; }
    public DateOnly AccrualDueDate { get; private set; }
    public decimal AccrualAmountBdt { get; private set; }
    public bool IsRealized { get; private set; }
    public DateTime? RealizedAtUtc { get; private set; }
    public string? RealizedByUserId { get; private set; }
    public string? VoucherNumber { get; private set; }

    #pragma warning disable CS8618
    private BankGuaranteeCommissionAccrualItem() { }
    #pragma warning restore CS8618

    internal BankGuaranteeCommissionAccrualItem(
        Guid id,
        Guid bankGuaranteeId,
        int periodNumber,
        DateOnly accrualDueDate,
        decimal accrualAmountBdt)
    {
        Id = id;
        BankGuaranteeId = bankGuaranteeId;
        PeriodNumber = periodNumber;
        AccrualDueDate = accrualDueDate;
        AccrualAmountBdt = accrualAmountBdt;
        IsRealized = false;
    }

    internal void MarkRealized(string officerUserId, string voucherNumber)
    {
        IsRealized = true;
        RealizedAtUtc = DateTime.UtcNow;
        RealizedByUserId = officerUserId.Trim();
        VoucherNumber = voucherNumber.Trim().ToUpperInvariant();
    }

    internal void SetVoucherNumber(string voucherNumber)
    {
        VoucherNumber = voucherNumber.Trim().ToUpperInvariant();
    }
}

public sealed class BankGuaranteeMarginLedgerEntry
{
    public Guid Id { get; private set; }
    public Guid BankGuaranteeId { get; private set; }
    public GuaranteeMarginActionType ActionType { get; private set; }
    public decimal AmountDeltaBdt { get; private set; }
    public decimal ResultingMarginBalanceBdt { get; private set; }
    public string? VoucherNumber { get; private set; }
    public string OfficerUserId { get; private set; } = null!;
    public string Remarks { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    #pragma warning disable CS8618
    private BankGuaranteeMarginLedgerEntry() { }
    #pragma warning restore CS8618

    internal BankGuaranteeMarginLedgerEntry(
        Guid id,
        Guid bankGuaranteeId,
        GuaranteeMarginActionType actionType,
        decimal amountDeltaBdt,
        decimal resultingMarginBalanceBdt,
        string? voucherNumber,
        string officerUserId,
        string remarks)
    {
        Id = id;
        BankGuaranteeId = bankGuaranteeId;
        ActionType = actionType;
        AmountDeltaBdt = amountDeltaBdt;
        ResultingMarginBalanceBdt = resultingMarginBalanceBdt;
        VoucherNumber = voucherNumber;
        OfficerUserId = officerUserId;
        Remarks = remarks;
        CreatedAtUtc = DateTime.UtcNow;
    }

    internal void SetVoucherNumber(string voucherNumber)
    {
        VoucherNumber = voucherNumber.Trim().ToUpperInvariant();
    }
}
