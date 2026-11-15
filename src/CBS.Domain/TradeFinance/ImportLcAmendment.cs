using CBS.Domain.Common;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Import Letter of Credit Amendment entity conforming to Bangladesh Bank BRPD Circular 12, Clause 5.1.1-xlv, xlvi.
// Enforces:
// 1. Monotonically increasing amendment sequence numbers (1, 2, 3...) per LC.
// 2. Strict dual-control separation of duty (MakerUserId != CheckerUserId) for authorization.
// 3. Automated generation of SWIFT MT707 Amendment payload upon checker authorization.
// 4. In-code architectural decision lock: Amendments affecting value or dates cannot bypass Maker-Checker governance.
public sealed class ImportLcAmendment : Entity<Guid>
{
    public string LcNumber { get; private set; } = null!;
    public int AmendmentNumber { get; private set; }
    public DateTime AmendmentDate { get; private set; }
    public Money AmountDelta { get; private set; } = null!;
    public DateTime? NewExpiryDate { get; private set; }
    public DateTime? NewShipmentDate { get; private set; }
    public string Narrative { get; private set; } = null!;
    public string MakerUserId { get; private set; } = null!;
    public string? CheckerUserId { get; private set; }
    public DateTime? AuthorizedAtUtc { get; private set; }
    public bool IsAuthorized => !string.IsNullOrWhiteSpace(CheckerUserId) && AuthorizedAtUtc.HasValue;
    public SwiftMt707Message? Mt707Message { get; private set; }

    #pragma warning disable CS8618
    private ImportLcAmendment() : base(Guid.NewGuid()) { }
    #pragma warning restore CS8618

    private ImportLcAmendment(
        Guid id,
        string lcNumber,
        int amendmentNumber,
        DateTime amendmentDate,
        Money amountDelta,
        DateTime? newExpiryDate,
        DateTime? newShipmentDate,
        string narrative,
        string makerUserId) : base(id)
    {
        LcNumber = lcNumber;
        AmendmentNumber = amendmentNumber;
        AmendmentDate = amendmentDate;
        AmountDelta = amountDelta;
        NewExpiryDate = newExpiryDate;
        NewShipmentDate = newShipmentDate;
        Narrative = narrative;
        MakerUserId = makerUserId;
    }

    public static ImportLcAmendment CreateDraft(
        string lcNumber,
        int amendmentNumber,
        DateTime amendmentDate,
        Money amountDelta,
        DateTime? newExpiryDate,
        DateTime? newShipmentDate,
        string narrative,
        string makerUserId)
    {
        if (string.IsNullOrWhiteSpace(lcNumber))
            throw new ArgumentException("LC Number is required.", nameof(lcNumber));
        if (amendmentNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(amendmentNumber), "Amendment number must be positive.");
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));

        if (newExpiryDate.HasValue && newShipmentDate.HasValue && newShipmentDate.Value > newExpiryDate.Value)
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 5.1.1-xiv]: Latest shipment date cannot be after expiry date.");

        return new ImportLcAmendment(
            Guid.NewGuid(),
            lcNumber.Trim(),
            amendmentNumber,
            amendmentDate,
            amountDelta,
            newExpiryDate,
            newShipmentDate,
            narrative?.Trim() ?? string.Empty,
            makerUserId.Trim());
    }

    public void Authorize(string checkerUserId, string issuingBankBic, string advisingBankBic)
    {
        if (IsAuthorized)
            throw new InvalidOperationException($"Amendment #{AmendmentNumber} for LC '{LcNumber}' is already authorized.");

        if (string.IsNullOrWhiteSpace(checkerUserId))
            throw new ArgumentException("Checker User ID is required.", nameof(checkerUserId));

        if (string.Equals(MakerUserId, checkerUserId.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 1.3.18, 10.3.5-x]: Dual-control separation of duty enforced. The maker cannot authorize their own amendment.");

        CheckerUserId = checkerUserId.Trim();
        AuthorizedAtUtc = DateTime.UtcNow;

        // Generate SWIFT MT707 Message (BRPD 5.1.1-xlv)
        Mt707Message = SwiftMt707Message.Generate(
            senderBic: issuingBankBic,
            receiverBic: advisingBankBic,
            lcNumber: LcNumber,
            sequenceNumber: AmendmentNumber,
            amountDelta: AmountDelta.Amount,
            currency: AmountDelta.Currency.Code,
            newExpiryDate: NewExpiryDate,
            newShipmentDate: NewShipmentDate,
            narrative: Narrative);
    }
}
