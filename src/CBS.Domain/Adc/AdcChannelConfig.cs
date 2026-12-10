using CBS.Domain.Common;
using CBS.Domain.Enums;

namespace CBS.Domain.Adc;

/// <summary>
/// Configurable Delivery Channel, Product Eligibility, Settlement Account &amp; FX Rate rule (BRPD 7.2.1-v, vii, viii, x, xviii).
/// </summary>
public sealed class AdcChannelConfig : Entity<string>
{
    public string ConfigId => Id;
    public AdcChannelType ChannelType { get; private set; }
    public string PaymentMethodCode { get; private set; } = null!;
    public string ProductCode { get; private set; } = null!;
    public bool IsEnabled { get; private set; }
    public decimal SingleTransactionLimit { get; private set; }
    public decimal DailyTransactionLimit { get; private set; }
    public int DailyVelocityCountLimit { get; private set; }
    public string SettlementGlAccountCode { get; private set; } = null!;
    public decimal FeeFlat { get; private set; }
    public int FeeRateBps { get; private set; }
    public string ForeignCurrencyCode { get; private set; } = "USD";
    public decimal ChannelFxRateToBdt { get; private set; } = 120.00m;
    public bool RequiresMfa { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private AdcChannelConfig() : base(string.Empty) { }

    public AdcChannelConfig(
        string configId,
        AdcChannelType channelType,
        string paymentMethodCode,
        string productCode,
        bool isEnabled,
        decimal singleTransactionLimit,
        decimal dailyTransactionLimit,
        int dailyVelocityCountLimit,
        string settlementGlAccountCode,
        decimal feeFlat = 0m,
        int feeRateBps = 0,
        string foreignCurrencyCode = "USD",
        decimal channelFxRateToBdt = 120.00m,
        bool requiresMfa = true) : base(configId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(configId))
            throw new ArgumentException("Config ID is required.", nameof(configId));
        if (string.IsNullOrWhiteSpace(paymentMethodCode))
            throw new ArgumentException("Payment method code is required.", nameof(paymentMethodCode));
        if (string.IsNullOrWhiteSpace(settlementGlAccountCode))
            throw new ArgumentException("Settlement GL account code is required.", nameof(settlementGlAccountCode));
        if (singleTransactionLimit <= 0 || dailyTransactionLimit < singleTransactionLimit)
            throw new ArgumentException("Single and daily limits must be positive and daily >= single.");
        if (dailyVelocityCountLimit <= 0)
            throw new ArgumentException("Daily velocity count limit must be positive.");
        if (channelFxRateToBdt <= 0)
            throw new ArgumentException("Channel FX rate must be positive.", nameof(channelFxRateToBdt));

        ChannelType = channelType;
        PaymentMethodCode = paymentMethodCode.Trim().ToUpperInvariant();
        ProductCode = string.IsNullOrWhiteSpace(productCode) ? "*" : productCode.Trim().ToUpperInvariant();
        IsEnabled = isEnabled;
        SingleTransactionLimit = singleTransactionLimit;
        DailyTransactionLimit = dailyTransactionLimit;
        DailyVelocityCountLimit = dailyVelocityCountLimit;
        SettlementGlAccountCode = settlementGlAccountCode.Trim();
        FeeFlat = Math.Max(0m, feeFlat);
        FeeRateBps = Math.Max(0, feeRateBps);
        ForeignCurrencyCode = string.IsNullOrWhiteSpace(foreignCurrencyCode) ? "USD" : foreignCurrencyCode.Trim().ToUpperInvariant();
        ChannelFxRateToBdt = channelFxRateToBdt;
        RequiresMfa = requiresMfa;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        bool isEnabled,
        decimal singleTransactionLimit,
        decimal dailyTransactionLimit,
        int dailyVelocityCountLimit,
        string settlementGlAccountCode,
        decimal feeFlat,
        int feeRateBps,
        string foreignCurrencyCode,
        decimal channelFxRateToBdt,
        bool requiresMfa)
    {
        if (singleTransactionLimit <= 0 || dailyTransactionLimit < singleTransactionLimit)
            throw new ArgumentException("Single and daily limits must be positive and daily >= single.");
        if (channelFxRateToBdt <= 0)
            throw new ArgumentException("Channel FX rate must be positive.", nameof(channelFxRateToBdt));

        IsEnabled = isEnabled;
        SingleTransactionLimit = singleTransactionLimit;
        DailyTransactionLimit = dailyTransactionLimit;
        DailyVelocityCountLimit = dailyVelocityCountLimit;
        SettlementGlAccountCode = settlementGlAccountCode.Trim();
        FeeFlat = Math.Max(0m, feeFlat);
        FeeRateBps = Math.Max(0, feeRateBps);
        ForeignCurrencyCode = string.IsNullOrWhiteSpace(foreignCurrencyCode) ? "USD" : foreignCurrencyCode.Trim().ToUpperInvariant();
        ChannelFxRateToBdt = channelFxRateToBdt;
        RequiresMfa = requiresMfa;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public decimal CalculateFee(decimal amount)
        => FeeFlat + Math.Round(amount * FeeRateBps / 10000m, 2, MidpointRounding.AwayFromZero);
}
