namespace CBS.Domain.ValueObjects;

// ARCHITECTURAL INTENT:
// SWIFT MT734 (Advice of Refusal) representation conforming to UCP 600 Article 16
// and Bangladesh Bank BRPD Circular 12, Clause 5.1.3-vi, viii.
// Strictly required when rejecting discrepant documents within 5 banking days.
public sealed record SwiftMt734Message
{
    public string SenderBic { get; }
    public string ReceiverBic { get; }
    public string LcNumber { get; }
    public string BillNumber { get; }
    public decimal BillAmount { get; }
    public string Currency { get; }
    public string Discrepancies { get; }
    public string DisposalOfDocuments { get; }
    public string RawMessageText { get; }
    public DateTime GeneratedAtUtc { get; }

    [System.Text.Json.Serialization.JsonConstructor]
    public SwiftMt734Message(
        string senderBic,
        string receiverBic,
        string lcNumber,
        string billNumber,
        decimal billAmount,
        string currency,
        string discrepancies,
        string disposalOfDocuments,
        string rawMessageText,
        DateTime generatedAtUtc)
    {
        SenderBic = senderBic;
        ReceiverBic = receiverBic;
        LcNumber = lcNumber;
        BillNumber = billNumber;
        BillAmount = billAmount;
        Currency = currency;
        Discrepancies = discrepancies;
        DisposalOfDocuments = disposalOfDocuments;
        RawMessageText = rawMessageText;
        GeneratedAtUtc = generatedAtUtc;
    }

    public static SwiftMt734Message Generate(
        string senderBic,
        string receiverBic,
        string lcNumber,
        string billNumber,
        decimal billAmount,
        string currency,
        string discrepancies,
        string disposalOfDocuments = "HOLDING DOCUMENTS AT YOUR RISK AND DISPOSAL PENDING FURTHER INSTRUCTIONS")
    {
        if (string.IsNullOrWhiteSpace(senderBic) || senderBic.Trim().Length < 8)
            throw new ArgumentException("Sender BIC must be a valid 8 or 11 character SWIFT code.", nameof(senderBic));
        if (string.IsNullOrWhiteSpace(receiverBic) || receiverBic.Trim().Length < 8)
            throw new ArgumentException("Receiver BIC must be a valid 8 or 11 character SWIFT code.", nameof(receiverBic));
        if (string.IsNullOrWhiteSpace(lcNumber))
            throw new ArgumentException("LC number is required.", nameof(lcNumber));
        if (string.IsNullOrWhiteSpace(billNumber))
            throw new ArgumentException("Bill number is required.", nameof(billNumber));
        if (string.IsNullOrWhiteSpace(discrepancies))
            throw new ArgumentException("Discrepancies list is required for MT734 Refusal.", nameof(discrepancies));

        var msg =
            $"{{1:F01{senderBic.Trim().ToUpperInvariant()}0000000000}}{{2:I734{receiverBic.Trim().ToUpperInvariant()}N}}{{4:\n" +
            $":20:{lcNumber.Trim()}\n" +
            $":21:{billNumber.Trim()}\n" +
            $":32A:{DateTime.UtcNow:yyMMdd}{currency.Trim().ToUpperInvariant()}{billAmount:F2}\n" +
            $":77J:\n{discrepancies.Trim().ToUpperInvariant()}\n" +
            $":77B:\n{disposalOfDocuments.Trim().ToUpperInvariant()}\n" +
            "-}";

        return new SwiftMt734Message(
            senderBic.Trim().ToUpperInvariant(),
            receiverBic.Trim().ToUpperInvariant(),
            lcNumber.Trim(),
            billNumber.Trim(),
            billAmount,
            currency.Trim().ToUpperInvariant(),
            discrepancies.Trim(),
            disposalOfDocuments.Trim(),
            msg,
            DateTime.UtcNow);
    }
}
