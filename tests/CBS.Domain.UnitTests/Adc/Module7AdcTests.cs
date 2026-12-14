using CBS.Domain.Adc;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;
using Xunit;

namespace CBS.Domain.UnitTests.Adc;

public sealed class Module7AdcTests
{
    [Fact]
    public void AgentOutlet_CashInAndCashOut_ShouldUpdateFloatAndAccrueCommission()
    {
        var outlet = new AgentOutlet(
            agentId: "AGT-001",
            agentName: "Dhaka Digital Agent",
            outletCode: "DHK-01",
            motherBranchCode: "001",
            district: "Dhaka",
            nidNumber: "1990123456789",
            tradeLicenseNo: "TL-9988",
            floatAccountNumber: AccountNumber.From("1010000001235"),
            initialFloatBalance: 200000m,
            maxFloatCap: 500000m,
            singleTransactionLimit: 50000m,
            dailyCashInLimit: 300000m,
            dailyCashOutLimit: 300000m,
            commissionRateBps: 50);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var cashInComm = outlet.ProcessCashIn(20000m, today);
        Assert.Equal(100m, cashInComm);
        Assert.Equal(180000m, outlet.CurrentFloatBalance);
        Assert.Equal(20000m, outlet.DailyCashInUsed);

        var cashOutComm = outlet.ProcessCashOut(10000m, today);
        Assert.Equal(50m, cashOutComm);
        Assert.Equal(190000m, outlet.CurrentFloatBalance);
        Assert.Equal(150m, outlet.TotalAccruedCommission);

        // Next day resets daily counters
        var nextDay = today.AddDays(1);
        outlet.ProcessCashIn(10000m, nextDay);
        Assert.Equal(10000m, outlet.DailyCashInUsed);
        Assert.Equal(0m, outlet.DailyCashOutUsed);
    }

    [Fact]
    public void AgentOutlet_CashInExceedingFloat_ShouldThrow()
    {
        var outlet = new AgentOutlet(
            "AGT-002", "Small Agent", "SML-01", "001", "Sylhet", "1234567890", "TL-1",
            AccountNumber.From("1010000001235"), 5000m, 100000m, 50000m, 100000m, 100000m);

        Assert.Throws<InvalidOperationException>(() =>
            outlet.ProcessCashIn(10000m, new DateOnly(2026, 12, 10)));
    }

    [Fact]
    public void MfsWalletLink_ShouldValidateBdMobileAndBinimoyVid_AndEnforceLimits()
    {
        var bkash = new MfsWalletLink(
            "LNK-1", "CIF001", AccountNumber.From("1010000001235"),
            MfsProviderType.Bkash, "01711223344", 30000m, 200000m);

        Assert.Equal("017****3344", bkash.MaskedWalletIdentifier);

        var binimoy = new MfsWalletLink(
            "LNK-2", "CIF001", AccountNumber.From("1010000001235"),
            MfsProviderType.BinimoyIdtp, "sagir@binimoy", 50000m, 300000m);

        Assert.Equal("sa***@binimoy", binimoy.MaskedWalletIdentifier);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        bkash.ValidateAndConsumeLimit(20000m, today);
        Assert.Throws<InvalidOperationException>(() => bkash.ValidateAndConsumeLimit(15000m, today));

        Assert.Throws<ArgumentException>(() =>
            new MfsWalletLink("LNK-BAD", "CIF001", AccountNumber.From("1010000001235"),
                MfsProviderType.Nagad, "99999"));
    }

    [Fact]
    public void CardCmsProfile_ShouldTokenizeAndPreventReactivatingHotlistedCard()
    {
        var card = new CardCmsProfile(
            "CARD-1", "4123456789015678", CardNetworkType.Visa,
            AccountNumber.From("1010000001235"), "CIF001", "Sagir Ahmed", "12/29");

        Assert.Equal("4123-****-****-5678", card.MaskedPan);
        Assert.DoesNotContain("4123456789015678", card.CardToken);
        Assert.Equal(64, card.CardToken.Length);

        card.Activate();
        Assert.Equal(CardLifecycleStatus.Active, card.Status);

        card.Hotlist("Lost card reported to Call Center");
        Assert.Throws<InvalidOperationException>(() => card.Activate());
    }

    [Fact]
    public void AdcSecurityControls_MfaLockoutAndSessionTimeout_ShouldEnforceIctSecurityRules()
    {
        var challenge = new AdcMfaChallenge(
            "MFA-1", "CIF001", AdcChannelType.InternetBanking,
            MfaDeliveryChannel.Sms, "***3344", "654321", expiryMinutes: 3, maxAttempts: 2);
        var now = challenge.IssuedAtUtc.AddMinutes(1);

        Assert.False(challenge.Verify("000000", now));
        Assert.False(challenge.IsLocked);
        Assert.False(challenge.Verify("111111", now));
        Assert.True(challenge.IsLocked);
        Assert.Throws<InvalidOperationException>(() => challenge.Verify("654321", now));

        var session = new AdcSecuritySession("SES-1", "CIF001", AdcChannelType.MobileApp, inactivityTimeoutMinutes: 10);
        Assert.True(session.RecordActivityOrTimeout(session.StartedAtUtc.AddMinutes(5)));
        Assert.False(session.RecordActivityOrTimeout(session.StartedAtUtc.AddMinutes(20)));
        Assert.Equal(AdcSecuritySessionStatus.TimedOut, session.Status);
    }

    [Fact]
    public void AdcChannelConfig_ShouldCalculateFeesAndStoreChannelFxRate()
    {
        var cfg = new AdcChannelConfig(
            "CFG-POS-STAR", AdcChannelType.Pos, "VISA", "*",
            isEnabled: true, singleTransactionLimit: 150000m, dailyTransactionLimit: 300000m,
            dailyVelocityCountLimit: 15, settlementGlAccountCode: "102010000",
            feeFlat: 15m, feeRateBps: 100, foreignCurrencyCode: "USD", channelFxRateToBdt: 121.50m);

        Assert.Equal(115m, cfg.CalculateFee(10000m));
        Assert.Equal(121.50m, cfg.ChannelFxRateToBdt);
    }
}
