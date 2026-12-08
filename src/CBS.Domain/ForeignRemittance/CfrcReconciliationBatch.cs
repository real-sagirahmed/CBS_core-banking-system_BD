using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.ForeignRemittance;

// ARCHITECTURAL INTENT:
// CFRC End-of-Day Nostro Reconciliation Aggregate Root conforming to Bangladesh Bank BRPD Circular 12,
// Clause 5.3.5 ("At the end of the day CFRC reconcile and cross check the executed transactions").
// Enforces:
// 1. Full EOD cross-matching of all inward and outward foreign remittances against Nostro mirror account entries.
// 2. Identification of unmatched breaks or currency discrepancies.
// 3. Status progression from Balanced to Discrepant / PendingInvestigation.
public sealed class CfrcReconciliationBatch : AggregateRoot<Guid>
{
    private readonly List<CfrcReconciliationItem> _items = [];

    public Guid BatchId => Id;
    public string BatchNumber { get; private set; } = null!;
    public DateOnly BatchDate { get; private set; }
    public string NostroAccountCode { get; private set; } = null!;
    public string CurrencyCode { get; private set; } = null!;
    public Money TotalInwardAmount { get; private set; } = null!;
    public Money TotalOutwardAmount { get; private set; } = null!;
    public int TotalExecutedCount => _items.Count;
    public int TotalMatchedCount => _items.Count(i => i.IsMatched);
    public Money TotalDiscrepancyAmount { get; private set; } = null!;
    public CfrcReconciliationStatus Status { get; private set; }
    public string ReconciliationOfficerId { get; private set; } = null!;
    public DateTime? ClosedAtUtc { get; private set; }
    public IReadOnlyCollection<CfrcReconciliationItem> Items => _items.AsReadOnly();
    public byte[] RowVersion { get; set; } = [];

    #pragma warning disable CS8618
    private CfrcReconciliationBatch() : base(Guid.Empty) { }
    #pragma warning restore CS8618

    private CfrcReconciliationBatch(Guid id) : base(id) { }

    public static CfrcReconciliationBatch Create(
        Guid batchId,
        string batchNumber,
        DateOnly batchDate,
        string nostroAccountCode,
        string currencyCode,
        string officerUserId)
    {
        if (string.IsNullOrWhiteSpace(batchNumber))
            throw new ArgumentException("Batch number is required.", nameof(batchNumber));
        if (string.IsNullOrWhiteSpace(nostroAccountCode))
            throw new ArgumentException("Nostro account code is required.", nameof(nostroAccountCode));
        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.", nameof(currencyCode));
        if (string.IsNullOrWhiteSpace(officerUserId))
            throw new ArgumentException("Officer User ID is required.", nameof(officerUserId));

        var curr = Currency.Create(currencyCode.Trim().ToUpperInvariant(), currencyCode.Trim().ToUpperInvariant(), currencyCode.Trim().ToUpperInvariant());

        return new CfrcReconciliationBatch(batchId == Guid.Empty ? Guid.NewGuid() : batchId)
        {
            BatchNumber = batchNumber.Trim().ToUpperInvariant(),
            BatchDate = batchDate,
            NostroAccountCode = nostroAccountCode.Trim().ToUpperInvariant(),
            CurrencyCode = curr.Code,
            TotalInwardAmount = Money.Zero(curr),
            TotalOutwardAmount = Money.Zero(curr),
            TotalDiscrepancyAmount = Money.Zero(curr),
            Status = CfrcReconciliationStatus.Balanced,
            ReconciliationOfficerId = officerUserId.Trim()
        };
    }

    public void AddReconciliationItem(
        string referenceNumber,
        RemittanceDirection direction,
        Money ledgerAmount,
        Money statementAmount,
        string? discrepancyNotes = null)
    {
        if (string.IsNullOrWhiteSpace(referenceNumber))
            throw new ArgumentException("Reference number is required.", nameof(referenceNumber));
        if (ClosedAtUtc.HasValue)
            throw new InvalidOperationException("Cannot add items to a closed reconciliation batch.");

        var curr = Currency.Create(CurrencyCode, CurrencyCode, CurrencyCode);
        decimal diff = Math.Abs(ledgerAmount.Amount - statementAmount.Amount);
        bool isMatched = diff == 0m;
        var diffMoney = new Money(diff, curr);

        var item = new CfrcReconciliationItem(
            id: Guid.NewGuid(),
            batchId: Id,
            referenceNumber: referenceNumber.Trim().ToUpperInvariant(),
            direction: direction,
            ledgerAmount: ledgerAmount,
            statementAmount: statementAmount,
            discrepancyAmount: diffMoney,
            isMatched: isMatched,
            discrepancyNotes: discrepancyNotes?.Trim());

        _items.Add(item);

        // Accumulate totals
        if (direction == RemittanceDirection.Inward)
            TotalInwardAmount += ledgerAmount;
        else
            TotalOutwardAmount += ledgerAmount;

        TotalDiscrepancyAmount += diffMoney;

        if (!isMatched)
            Status = CfrcReconciliationStatus.Discrepant;
    }

    public void FinalizeBatch()
    {
        if (ClosedAtUtc.HasValue)
            throw new InvalidOperationException("Reconciliation batch is already finalized.");

        ClosedAtUtc = DateTime.UtcNow;
        if (TotalDiscrepancyAmount.Amount > 0)
        {
            Status = CfrcReconciliationStatus.Discrepant;
        }
        else
        {
            Status = CfrcReconciliationStatus.Balanced;
        }
    }
}

public sealed class CfrcReconciliationItem
{
    public Guid Id { get; private set; }
    public Guid BatchId { get; private set; }
    public string ReferenceNumber { get; private set; } = null!;
    public RemittanceDirection Direction { get; private set; }
    public Money LedgerAmount { get; private set; } = null!;
    public Money StatementAmount { get; private set; } = null!;
    public Money DiscrepancyAmount { get; private set; } = null!;
    public bool IsMatched { get; private set; }
    public string? DiscrepancyNotes { get; private set; }

    #pragma warning disable CS8618
    private CfrcReconciliationItem() { }
    #pragma warning restore CS8618

    internal CfrcReconciliationItem(
        Guid id,
        Guid batchId,
        string referenceNumber,
        RemittanceDirection direction,
        Money ledgerAmount,
        Money statementAmount,
        Money discrepancyAmount,
        bool isMatched,
        string? discrepancyNotes)
    {
        Id = id;
        BatchId = batchId;
        ReferenceNumber = referenceNumber;
        Direction = direction;
        LedgerAmount = ledgerAmount;
        StatementAmount = statementAmount;
        DiscrepancyAmount = discrepancyAmount;
        IsMatched = isMatched;
        DiscrepancyNotes = discrepancyNotes;
    }
}
