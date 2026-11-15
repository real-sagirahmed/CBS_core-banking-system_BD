namespace CBS.Domain.ValueObjects;

// ARCHITECTURAL INTENT:
// SWIFT MT202 (Financial Institution Transfer) representation conforming to SWIFT Category 2
// and Bangladesh Bank BRPD Circular 12, Clause 5.1.4-vii, 5.1.9-ii.
// Used for interbank reimbursement from issuing bank Nostro account to negotiating/reimbursing bank.
public sealed record SwiftMt202Message
{
    public string SenderBic { get; }
    public string ReceiverBic { get; }
    public string TransactionReference { get; }
    public string RelatedReference { get; }
    public DateTime ValueDate { get; }
    public string Currency { get; }
    public decimal Amount { get; }
    public string OrderingInstitutionBic { get; }
    public string BeneficiaryBankBic { get; }
    public string RawMessageText { get; }
    public DateTime GeneratedAtUtc { get; }

    [System.Text.Json.Serialization.JsonConstructor]
    public SwiftMt202Message(
        string senderBic,
        string receiverBic,
        string transactionReference,
        string relatedReference,
        DateTime valueDate,
        string currency,
        decimal amount,
        string orderingInstitutionBic,
        string beneficiaryBankBic,
        string rawMessageText,
        DateTime generatedAtUtc)
    {
        SenderBic = senderBic;
        ReceiverBic = receiverBic;
        TransactionReference = transactionReference;
        RelatedReference = relatedReference;
        ValueDate = valueDate;
        Currency = currency;
        Amount = amount;
        OrderingInstitutionBic = orderingInstitutionBic;
        BeneficiaryBankBic = beneficiaryBankBic;
        RawMessageText = rawMessageText;
        GeneratedAtUtc = generatedAtUtc;
    }

    public static SwiftMt202Message Generate(
        string senderBic,
        string receiverBic,
        string transactionReference,
        string relatedReference,
        DateTime valueDate,
        string currency,
        decimal amount,
        string orderingInstitutionBic,
        string beneficiaryBankBic)
    {
        if (string.IsNullOrWhiteSpace(senderBic) || senderBic.Trim().Length < 8)
            throw new ArgumentException("Sender BIC must be a valid 8 or 11 character SWIFT code.", nameof(senderBic));
        if (string.IsNullOrWhiteSpace(receiverBic) || receiverBic.Trim().Length < 8)
            throw new ArgumentException("Receiver BIC must be a valid 8 or 11 character SWIFT code.", nameof(receiverBic));
        if (string.IsNullOrWhiteSpace(transactionReference))
            throw new ArgumentException("Transaction reference is required.", nameof(transactionReference));
        if (string.IsNullOrWhiteSpace(relatedReference))
            throw new ArgumentException("Related reference (LC / Bill No) is required.", nameof(relatedReference));

        var msg =
            $"{{1:F01{senderBic.Trim().ToUpperInvariant()}0000000000}}{{2:I202{receiverBic.Trim().ToUpperInvariant()}N}}{{4:\n" +
            $":20:{transactionReference.Trim()}\n" +
            $":21:{relatedReference.Trim()}\n" +
            $":32A:{valueDate:yyMMdd}{currency.Trim().ToUpperInvariant()}{amount:F2}\n" +
            $":52A:{orderingInstitutionBic.Trim().ToUpperInvariant()}\n" +
            $":58A:{beneficiaryBankBic.Trim().ToUpperInvariant()}\n" +
            "-}";

        return new SwiftMt202Message(
            senderBic.Trim().ToUpperInvariant(),
            receiverBic.Trim().ToUpperInvariant(),
            transactionReference.Trim(),
            relatedReference.Trim(),
            valueDate,
            currency.Trim().ToUpperInvariant(),
            amount,
            orderingInstitutionBic.Trim().ToUpperInvariant(),
            beneficiaryBankBic.Trim().ToUpperInvariant(),
            msg,
            DateTime.UtcNow);
    }
}
