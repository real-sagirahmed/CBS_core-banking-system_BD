using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Inward Documentary Collection (DP / DA) Aggregate Root conforming to ICC URC 522
// and Bangladesh Bank BRPD Circular 12, Clause 5.1.11.
// Invariants:
// 1. Documents Against Payment (DP) requires immediate payment before document release (TenorDays == 0).
// 2. Documents Against Acceptance (DA) records drawee acceptance prior to maturity payment.
// 3. Dual-control governance for bill registration and payment settlement.
public sealed class InwardDocumentaryCollection : AggregateRoot<string>
{
    public string CollectionNumber => Id;
    public string RemittingBankBic { get; private set; } = null!;
    public string RemittingBankReference { get; private set; } = null!;
    public string DraweeCif { get; private set; } = null!;
    public string DraweeName { get; private set; } = null!;
    public string DrawerName { get; private set; } = null!;
    public string DrawerCountry { get; private set; } = null!;
    public InwardCollectionType CollectionType { get; private set; }
    public Money BillAmount { get; private set; } = null!;
    public DateTime LodgedDate { get; private set; }
    public int TenorDays { get; private set; }
    public DateTime MaturityDate { get; private set; }
    public InwardCollectionStatus Status { get; private set; }
    public DateTime? AcceptedAtUtc { get; private set; }
    public string? AcceptedByUserId { get; private set; }
    public DateTime? PaidAtUtc { get; private set; }
    public string? PaymentReference { get; private set; }
    public string? ProtestReason { get; private set; }
    public string MakerUserId { get; private set; } = null!;
    public string? CheckerUserId { get; private set; }
    public string BranchCode { get; private set; } = null!;

    #pragma warning disable CS8618
    private InwardDocumentaryCollection() : base(string.Empty) { }
    #pragma warning restore CS8618

    private InwardDocumentaryCollection(string collectionNumber) : base(collectionNumber) { }

    public static InwardDocumentaryCollection Register(
        string collectionNumber,
        string remittingBankBic,
        string remittingBankReference,
        string draweeCif,
        string draweeName,
        string drawerName,
        string drawerCountry,
        InwardCollectionType collectionType,
        Money billAmount,
        DateTime lodgedDate,
        int tenorDays,
        string makerUserId,
        string branchCode = "001")
    {
        if (string.IsNullOrWhiteSpace(collectionNumber))
            throw new ArgumentException("Collection number is required.", nameof(collectionNumber));
        if (string.IsNullOrWhiteSpace(remittingBankBic))
            throw new ArgumentException("Remitting Bank BIC is required.", nameof(remittingBankBic));
        if (string.IsNullOrWhiteSpace(draweeCif))
            throw new ArgumentException("Drawee CIF is required.", nameof(draweeCif));
        if (string.IsNullOrWhiteSpace(drawerName))
            throw new ArgumentException("Drawer name is required.", nameof(drawerName));
        if (billAmount.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(billAmount), "Bill amount must be positive.");
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));

        if (collectionType == InwardCollectionType.DocumentsAgainstPayment_DP && tenorDays != 0)
            throw new InvalidOperationException("Documents Against Payment (DP) collection must have zero tenor days (Sight presentation).");

        var maturityDate = lodgedDate.AddDays(tenorDays);

        return new InwardDocumentaryCollection(collectionNumber.Trim())
        {
            RemittingBankBic = remittingBankBic.Trim().ToUpperInvariant(),
            RemittingBankReference = remittingBankReference?.Trim() ?? string.Empty,
            DraweeCif = draweeCif.Trim(),
            DraweeName = draweeName.Trim(),
            DrawerName = drawerName.Trim(),
            DrawerCountry = drawerCountry?.Trim() ?? "UNKNOWN",
            CollectionType = collectionType,
            BillAmount = billAmount,
            LodgedDate = lodgedDate,
            TenorDays = tenorDays,
            MaturityDate = maturityDate,
            Status = InwardCollectionStatus.Registered,
            MakerUserId = makerUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim()
        };
    }

    public void AcceptByDrawee(string checkerUserId)
    {
        if (Status != InwardCollectionStatus.Registered)
            throw new InvalidOperationException($"Cannot accept collection in status '{Status}'. Must be in Registered status.");

        if (CollectionType != InwardCollectionType.DocumentsAgainstAcceptance_DA)
            throw new InvalidOperationException("Only Documents Against Acceptance (DA) collections require separate acceptance before payment.");

        if (string.IsNullOrWhiteSpace(checkerUserId))
            throw new ArgumentException("Checker User ID is required.", nameof(checkerUserId));

        AcceptedAtUtc = DateTime.UtcNow;
        AcceptedByUserId = checkerUserId.Trim();
        CheckerUserId = checkerUserId.Trim();
        Status = InwardCollectionStatus.AcceptedByDrawee;
    }

    public void SettlePayment(string paymentReference, string settledByUserId)
    {
        if (Status == InwardCollectionStatus.PaidAndSettled)
            throw new InvalidOperationException($"Collection '{CollectionNumber}' is already settled.");

        if (CollectionType == InwardCollectionType.DocumentsAgainstAcceptance_DA && Status != InwardCollectionStatus.AcceptedByDrawee)
            throw new InvalidOperationException("DA collection must be accepted by drawee before payment settlement.");

        if (string.IsNullOrWhiteSpace(paymentReference))
            throw new ArgumentException("Payment reference is required.", nameof(paymentReference));

        Status = InwardCollectionStatus.PaidAndSettled;
        PaidAtUtc = DateTime.UtcNow;
        PaymentReference = paymentReference.Trim();
        CheckerUserId = settledByUserId.Trim();
    }

    public void ProtestAndRefuse(string reason, string refusedByUserId)
    {
        if (Status == InwardCollectionStatus.PaidAndSettled)
            throw new InvalidOperationException("Cannot protest an already settled collection bill.");

        Status = InwardCollectionStatus.ProtestedRefused;
        ProtestReason = reason?.Trim() ?? "Collection Bill Refused by Drawee";
        CheckerUserId = refusedByUserId.Trim();
    }
}
