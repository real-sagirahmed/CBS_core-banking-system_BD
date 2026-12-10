using CBS.Domain.Enums;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT:
// Persisted child audit entities and Standard Common Clause library for Module 5.5 (Back-to-Back LC)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.5.1-xxii, xxiii, xxiv, xxx, xxxi, xxxiv, xxxvii.

public sealed class BackToBackDocumentReceipt
{
    public Guid Id { get; private set; }
    public string B2bLcNumber { get; private set; } = null!;
    public string DocumentRefNumber { get; private set; } = null!;
    public DateOnly DocumentReceivedDate { get; private set; }
    public DateOnly? AcceptanceDate { get; private set; }
    public DateOnly MaturityDate { get; private set; }
    public decimal BillAmount { get; private set; }
    public B2bDocumentStatus Status { get; private set; }
    public string? DiscrepancyDetails { get; private set; }
    public string? Remarks { get; private set; }
    public string RecordedByUserId { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    #pragma warning disable CS8618
    private BackToBackDocumentReceipt() { }
    #pragma warning restore CS8618

    internal BackToBackDocumentReceipt(
        Guid id,
        string b2bLcNumber,
        string documentRefNumber,
        DateOnly documentReceivedDate,
        DateOnly? acceptanceDate,
        DateOnly maturityDate,
        decimal billAmount,
        B2bDocumentStatus status,
        string? discrepancyDetails,
        string? remarks,
        string recordedByUserId)
    {
        Id = id;
        B2bLcNumber = b2bLcNumber;
        DocumentRefNumber = documentRefNumber;
        DocumentReceivedDate = documentReceivedDate;
        AcceptanceDate = acceptanceDate;
        MaturityDate = maturityDate;
        BillAmount = billAmount;
        Status = status;
        DiscrepancyDetails = discrepancyDetails;
        Remarks = remarks;
        RecordedByUserId = recordedByUserId;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public sealed class BackToBackHistoryEntry
{
    public Guid Id { get; private set; }
    public string B2bLcNumber { get; private set; } = null!;
    public string EventType { get; private set; } = null!;
    public string Remarks { get; private set; } = null!;
    public string? SpecialInstruction { get; private set; }
    public string? LinkedSgNumber { get; private set; }
    public string ActorUserId { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    #pragma warning disable CS8618
    private BackToBackHistoryEntry() { }
    #pragma warning restore CS8618

    internal BackToBackHistoryEntry(
        Guid id,
        string b2bLcNumber,
        string eventType,
        string remarks,
        string? specialInstruction,
        string? linkedSgNumber,
        string actorUserId)
    {
        Id = id;
        B2bLcNumber = b2bLcNumber;
        EventType = eventType;
        Remarks = remarks;
        SpecialInstruction = specialInstruction;
        LinkedSgNumber = linkedSgNumber;
        ActorUserId = actorUserId;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public sealed class TradeCommonClause
{
    public Guid Id { get; private set; }
    public string ClauseCode { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string FullClauseText { get; private set; } = null!;
    public bool IsActive { get; private set; }

    #pragma warning disable CS8618
    private TradeCommonClause() { }
    #pragma warning restore CS8618

    public TradeCommonClause(Guid id, string clauseCode, string title, string fullClauseText, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(clauseCode)) throw new ArgumentException("Clause code is required.", nameof(clauseCode));
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.", nameof(title));
        if (string.IsNullOrWhiteSpace(fullClauseText)) throw new ArgumentException("Clause text is required.", nameof(fullClauseText));

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        ClauseCode = clauseCode.Trim().ToUpperInvariant();
        Title = title.Trim();
        FullClauseText = fullClauseText.Trim();
        IsActive = isActive;
    }
}
