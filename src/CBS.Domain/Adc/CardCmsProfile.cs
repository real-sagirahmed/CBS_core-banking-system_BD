using System.Security.Cryptography;
using System.Text;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Adc;

/// <summary>
/// Aggregate Root for Card Management System (CMS) synchronization &amp; PCI-DSS tokenized card storage (BRPD 7.1-k, 7.2.1-iii, iv).
/// Raw PANs are never stored; only SHA-256 deterministic tokens and masked PANs are persisted.
/// </summary>
public sealed class CardCmsProfile : AggregateRoot<string>
{
    public string CardId => Id;
    public string CardToken { get; private set; } = null!;
    public string MaskedPan { get; private set; } = null!;
    public CardNetworkType CardNetwork { get; private set; }
    public AccountNumber AccountNumber { get; private set; } = null!;
    public string CifNumber { get; private set; } = null!;
    public string CardholderName { get; private set; } = null!;
    public CardLifecycleStatus Status { get; private set; }
    public decimal DailyAtmLimit { get; private set; }
    public decimal DailyPosLimit { get; private set; }
    public bool EcommerceEnabled { get; private set; }
    public bool InternationalEnabled { get; private set; }
    public string ExpiryMonthYear { get; private set; } = null!;
    public string CmsSyncStatus { get; private set; } = null!;
    public string? LastCmsSyncReference { get; private set; }
    public DateTime? LastCmsSyncedAtUtc { get; private set; }
    public string? BlockReason { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private CardCmsProfile() : base(string.Empty) { }

    public CardCmsProfile(
        string cardId,
        string rawPan,
        CardNetworkType cardNetwork,
        AccountNumber accountNumber,
        string cifNumber,
        string cardholderName,
        string expiryMonthYear,
        decimal dailyAtmLimit = 100000m,
        decimal dailyPosLimit = 200000m,
        bool ecommerceEnabled = false,
        bool internationalEnabled = false) : base(cardId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(cardId))
            throw new ArgumentException("Card ID is required.", nameof(cardId));
        if (string.IsNullOrWhiteSpace(cifNumber))
            throw new ArgumentException("CIF Number is required.", nameof(cifNumber));
        if (string.IsNullOrWhiteSpace(cardholderName))
            throw new ArgumentException("Cardholder name is required.", nameof(cardholderName));
        if (dailyAtmLimit <= 0 || dailyPosLimit <= 0)
            throw new ArgumentException("Daily ATM and POS limits must be positive.");

        var cleanPan = rawPan.Replace("-", "").Replace(" ", "").Trim();
        if (cleanPan.Length < 12)
            throw new ArgumentException("Card PAN must contain at least 12 characters.", nameof(rawPan));

        CardToken = ComputeSha256Token(cleanPan);
        MaskedPan = AdcTransaction.MaskCardNumber(cleanPan);
        CardNetwork = cardNetwork;
        AccountNumber = accountNumber;
        CifNumber = cifNumber.Trim().ToUpperInvariant();
        CardholderName = cardholderName.Trim();
        ExpiryMonthYear = expiryMonthYear.Trim();
        DailyAtmLimit = dailyAtmLimit;
        DailyPosLimit = dailyPosLimit;
        EcommerceEnabled = ecommerceEnabled;
        InternationalEnabled = internationalEnabled;
        Status = CardLifecycleStatus.Issued;
        CmsSyncStatus = "PendingSync";
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (Status == CardLifecycleStatus.Hotlisted || Status == CardLifecycleStatus.Expired)
            throw new InvalidOperationException($"Cannot activate card in '{Status}' status.");
        Status = CardLifecycleStatus.Active;
        BlockReason = null;
    }

    public void TemporaryBlock(string reason)
    {
        if (Status == CardLifecycleStatus.Hotlisted)
            throw new InvalidOperationException("Hotlisted card cannot be downgraded to temporary block.");
        Status = CardLifecycleStatus.TemporaryBlocked;
        BlockReason = reason.Trim();
    }

    public void Hotlist(string reason)
    {
        Status = CardLifecycleStatus.Hotlisted;
        BlockReason = reason.Trim();
    }

    public void RecordCmsSync(string syncReference)
    {
        CmsSyncStatus = "Synced";
        LastCmsSyncReference = syncReference.Trim();
        LastCmsSyncedAtUtc = DateTime.UtcNow;
    }

    private static string ComputeSha256Token(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
