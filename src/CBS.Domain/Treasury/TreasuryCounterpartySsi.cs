using CBS.Domain.Common;

namespace CBS.Domain.Treasury;

// ARCHITECTURAL INTENT: Counterparty Standard Settlement Instructions (SSI) Aggregate Root
// per Bangladesh Bank BRPD Circular No. 12 (Modules 6.4.1-iii, 6.5.5).
public sealed class TreasuryCounterpartySsi : AggregateRoot<Guid>
{
    public string CounterpartyBankBic { get; private set; } = null!;
    public string Currency { get; private set; } = null!;
    public string CorrespondentBic { get; private set; } = null!;
    public string NostroAccountNumber { get; private set; } = null!;
    public string? RoutingInfo { get; private set; }
    public bool IsDefault { get; private set; }
    public bool IsActive { get; private set; }
    public string ApprovedByUserId { get; private set; } = null!;
    public DateTime UpdatedAtUtc { get; private set; }

    private TreasuryCounterpartySsi() : base(Guid.Empty) { }

    public TreasuryCounterpartySsi(
        Guid id,
        string counterpartyBankBic,
        string currency,
        string correspondentBic,
        string nostroAccountNumber,
        string? routingInfo,
        bool isDefault,
        string approvedByUserId)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(counterpartyBankBic))
            throw new ArgumentException("Counterparty BIC is required.", nameof(counterpartyBankBic));
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency is required.", nameof(currency));
        if (string.IsNullOrWhiteSpace(correspondentBic))
            throw new ArgumentException("Correspondent BIC is required.", nameof(correspondentBic));
        if (string.IsNullOrWhiteSpace(nostroAccountNumber))
            throw new ArgumentException("Nostro account number is required.", nameof(nostroAccountNumber));

        CounterpartyBankBic = counterpartyBankBic.Trim().ToUpperInvariant();
        Currency = currency.Trim().ToUpperInvariant();
        CorrespondentBic = correspondentBic.Trim().ToUpperInvariant();
        NostroAccountNumber = nostroAccountNumber.Trim();
        RoutingInfo = string.IsNullOrWhiteSpace(routingInfo) ? null : routingInfo.Trim();
        IsDefault = isDefault;
        IsActive = true;
        ApprovedByUserId = string.IsNullOrWhiteSpace(approvedByUserId) ? "TREASURY_ADMIN01" : approvedByUserId.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateInstruction(string correspondentBic, string nostroAccountNumber, string? routingInfo, bool isDefault, string approvedByUserId)
    {
        CorrespondentBic = correspondentBic.Trim().ToUpperInvariant();
        NostroAccountNumber = nostroAccountNumber.Trim();
        RoutingInfo = string.IsNullOrWhiteSpace(routingInfo) ? null : routingInfo.Trim();
        IsDefault = isDefault;
        ApprovedByUserId = string.IsNullOrWhiteSpace(approvedByUserId) ? ApprovedByUserId : approvedByUserId.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
