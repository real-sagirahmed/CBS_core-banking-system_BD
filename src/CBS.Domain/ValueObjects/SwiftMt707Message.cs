namespace CBS.Domain.ValueObjects;

// ARCHITECTURAL INTENT:
// SWIFT MT707 (Amendment to a Documentary Credit) representation conforming to SWIFT Standards MT Category 7
// and Bangladesh Bank BRPD Circular 12, Clause 5.1.1-xlv, xlvi.
public sealed record SwiftMt707Message
{
    public string SenderBic { get; }
    public string ReceiverBic { get; }
    public string LcNumber { get; }
    public int SequenceNumber { get; }
    public decimal AmountDelta { get; }
    public string Currency { get; }
    public DateTime? NewExpiryDate { get; }
    public DateTime? NewShipmentDate { get; }
    public string Narrative { get; }
    public string RawMessageText { get; }
    public DateTime GeneratedAtUtc { get; }

    [System.Text.Json.Serialization.JsonConstructor]
    public SwiftMt707Message(
        string senderBic,
        string receiverBic,
        string lcNumber,
        int sequenceNumber,
        decimal amountDelta,
        string currency,
        DateTime? newExpiryDate,
        DateTime? newShipmentDate,
        string narrative,
        string rawMessageText,
        DateTime generatedAtUtc)
    {
        SenderBic = senderBic;
        ReceiverBic = receiverBic;
        LcNumber = lcNumber;
        SequenceNumber = sequenceNumber;
        AmountDelta = amountDelta;
        Currency = currency;
        NewExpiryDate = newExpiryDate;
        NewShipmentDate = newShipmentDate;
        Narrative = narrative;
        RawMessageText = rawMessageText;
        GeneratedAtUtc = generatedAtUtc;
    }

    public static SwiftMt707Message Generate(
        string senderBic,
        string receiverBic,
        string lcNumber,
        int sequenceNumber,
        decimal amountDelta,
        string currency,
        DateTime? newExpiryDate,
        DateTime? newShipmentDate,
        string narrative)
    {
        if (string.IsNullOrWhiteSpace(senderBic) || senderBic.Trim().Length < 8)
            throw new ArgumentException("Sender BIC must be a valid 8 or 11 character SWIFT code.", nameof(senderBic));
        if (string.IsNullOrWhiteSpace(receiverBic) || receiverBic.Trim().Length < 8)
            throw new ArgumentException("Receiver BIC must be a valid 8 or 11 character SWIFT code.", nameof(receiverBic));
        if (string.IsNullOrWhiteSpace(lcNumber))
            throw new ArgumentException("LC number is required.", nameof(lcNumber));
        if (sequenceNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(sequenceNumber), "Amendment sequence number must be positive.");

        var msg =
            $"{{1:F01{senderBic.Trim().ToUpperInvariant()}0000000000}}{{2:I707{receiverBic.Trim().ToUpperInvariant()}N}}{{4:\n" +
            $":20:{lcNumber.Trim()}\n" +
            $":26E:{sequenceNumber}\n" +
            $":30:{DateTime.UtcNow:yyMMdd}\n";

        if (amountDelta > 0)
            msg += $":32B:{currency.Trim().ToUpperInvariant()}{amountDelta:F2}\n";
        else if (amountDelta < 0)
            msg += $":33B:{currency.Trim().ToUpperInvariant()}{Math.Abs(amountDelta):F2}\n";

        if (newExpiryDate.HasValue)
            msg += $":31E:{newExpiryDate.Value:yyMMdd}\n";

        if (newShipmentDate.HasValue)
            msg += $":44C:{newShipmentDate.Value:yyMMdd}\n";

        if (!string.IsNullOrWhiteSpace(narrative))
            msg += $":79:{narrative.Trim().ToUpperInvariant()}\n";

        msg += "-}";

        return new SwiftMt707Message(
            senderBic.Trim().ToUpperInvariant(),
            receiverBic.Trim().ToUpperInvariant(),
            lcNumber.Trim(),
            sequenceNumber,
            amountDelta,
            currency.Trim().ToUpperInvariant(),
            newExpiryDate,
            newShipmentDate,
            narrative?.Trim() ?? string.Empty,
            msg,
            DateTime.UtcNow);
    }
}
