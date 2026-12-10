using CBS.Domain.Enums;
using CBS.Domain.Treasury;
using CBS.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace CBS.Domain.UnitTests;

public class TreasuryTests
{
    [Fact]
    public void TreasuryDeal_WhenValueDateBeforeDealDate_ShouldThrowViolation()
    {
        var dealDate = new DateTime(2026, 6, 10);
        var invalidValueDate = new DateTime(2026, 6, 9); // Earlier than deal date!

        var act = () => TreasuryDeal.CaptureByFrontOffice(
            dealReference: "TR-FX-2026-0001",
            type: TreasuryDealType.FxSpot,
            direction: DealDirection.Buy,
            counterpartyBankBic: "SCBLBDDX",
            counterpartyName: "Standard Chartered Bank Bangladesh",
            primaryAmount: new Money(1000000m, Currency.USD),
            secondaryAmount: new Money(120000000m, Currency.BDT),
            exchangeRate: 120.00m,
            interestRate: 0m,
            dealDate: dealDate,
            valueDate: invalidValueDate,
            frontOfficeDealerUserId: "DEALER_01");

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Value date cannot be earlier than deal trade date*");
    }

    [Fact]
    public void TreasuryDeal_MidOfficeVerification_WhenDealerVerifiesOwnDeal_ShouldThrowViolation()
    {
        var deal = TreasuryDeal.CaptureByFrontOffice(
            dealReference: "TR-FX-2026-0001",
            type: TreasuryDealType.FxSpot,
            direction: DealDirection.Buy,
            counterpartyBankBic: "SCBLBDDX",
            counterpartyName: "Standard Chartered Bank Bangladesh",
            primaryAmount: new Money(1000000m, Currency.USD),
            secondaryAmount: new Money(120000000m, Currency.BDT),
            exchangeRate: 120.00m,
            interestRate: 0m,
            dealDate: new DateTime(2026, 6, 10),
            valueDate: new DateTime(2026, 6, 12),
            frontOfficeDealerUserId: "DEALER_01");

        // Act: Front office dealer attempting mid-office verification
        var act = () => deal.VerifyByMidOffice("DEALER_01");

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Front-office dealer cannot perform mid-office risk and limit verification*");
    }

    [Fact]
    public void TreasuryDeal_BackOfficeSettlement_WhenDealNotVerifiedByMidOffice_ShouldThrowViolation()
    {
        var deal = TreasuryDeal.CaptureByFrontOffice(
            dealReference: "TR-FX-2026-0001",
            type: TreasuryDealType.FxSpot,
            direction: DealDirection.Buy,
            counterpartyBankBic: "SCBLBDDX",
            counterpartyName: "Standard Chartered Bank Bangladesh",
            primaryAmount: new Money(1000000m, Currency.USD),
            secondaryAmount: new Money(120000000m, Currency.BDT),
            exchangeRate: 120.00m,
            interestRate: 0m,
            dealDate: new DateTime(2026, 6, 10),
            valueDate: new DateTime(2026, 6, 12),
            frontOfficeDealerUserId: "DEALER_01");

        // Act: Settling directly from back office without mid-office verification
        var act = () => deal.SettleByBackOffice("SETTLEMENT_OFFICER_01");

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Settlement is prohibited before mid-office risk and limit verification*");
    }

    [Fact]
    public void TreasuryDeal_BackOfficeSettlement_WhenDealerOrMidOfficeSettles_ShouldThrowViolation()
    {
        var deal = TreasuryDeal.CaptureByFrontOffice(
            dealReference: "TR-FX-2026-0001",
            type: TreasuryDealType.FxSpot,
            direction: DealDirection.Buy,
            counterpartyBankBic: "SCBLBDDX",
            counterpartyName: "Standard Chartered Bank Bangladesh",
            primaryAmount: new Money(1000000m, Currency.USD),
            secondaryAmount: new Money(120000000m, Currency.BDT),
            exchangeRate: 120.00m,
            interestRate: 0m,
            dealDate: new DateTime(2026, 6, 10),
            valueDate: new DateTime(2026, 6, 12),
            frontOfficeDealerUserId: "DEALER_01");

        deal.VerifyByMidOffice("MID_OFFICE_01");

        // Act 1: Dealer attempting back-office settlement
        var actDealer = () => deal.SettleByBackOffice("DEALER_01");
        actDealer.Should().Throw<InvalidOperationException>()
            .WithMessage("*Front-office dealer strictly prohibited from executing back-office settlement*");

        // Act 2: Mid-office risk officer attempting back-office settlement
        var actMidOffice = () => deal.SettleByBackOffice("MID_OFFICE_01");
        actMidOffice.Should().Throw<InvalidOperationException>()
            .WithMessage("*Mid-office risk officer strictly prohibited from executing back-office settlement*");
    }

    [Fact]
    public void TreasuryDeal_ValidThreeTierLifecycle_ShouldTransitionToSettled()
    {
        var deal = TreasuryDeal.CaptureByFrontOffice(
            dealReference: "TR-MM-2026-0001",
            type: TreasuryDealType.CallMoneyBorrowing,
            direction: DealDirection.Borrow,
            counterpartyBankBic: "EBLBBDDH",
            counterpartyName: "Eastern Bank PLC",
            primaryAmount: new Money(50000000m, Currency.BDT),
            secondaryAmount: new Money(50000000m, Currency.BDT),
            exchangeRate: 1.00m,
            interestRate: 9.50m,
            dealDate: new DateTime(2026, 6, 10),
            valueDate: new DateTime(2026, 6, 11),
            frontOfficeDealerUserId: "FRONT_DEALER_A");

        deal.Status.Should().Be(TreasuryDealStatus.CapturedByFrontOffice);

        deal.VerifyByMidOffice("MID_RISK_OFFICER_B");
        deal.Status.Should().Be(TreasuryDealStatus.VerifiedByMidOffice);

        deal.SettleByBackOffice("BACK_SETTLEMENT_C");
        deal.Status.Should().Be(TreasuryDealStatus.SettledByBackOffice);
        deal.SettledAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void CrrSlrPosition_Conventional_WhenCrrBelow3Point5Percent_ShouldDetectCrrShortfall()
    {
        // NDTL = 10,000,000,000 BDT (1,000 Crore)
        // 3.50% daily minimum = 350,000,000 BDT (35 Crore)
        // Maintained = 300,000,000 BDT (30 Crore) -> 50,000,000 BDT shortfall!
        var ndtl = new Money(10000000000m, Currency.BDT);
        var maintainedCrr = new Money(300000000m, Currency.BDT);
        var maintainedSlr = new Money(1500000000m, Currency.BDT); // 15% > 13%

        var pos = CrrSlrPosition.Calculate(ndtl, BankingType.Conventional, maintainedCrr, maintainedSlr);

        pos.HasCrrShortfall.Should().BeTrue();
        pos.ActualCrrPercentage.Should().Be(3.00m);
        pos.CrrShortfallOrSurplusAmount.Amount.Should().Be(-50000000m);

        pos.HasSlrShortfall.Should().BeFalse();
        pos.ActualSlrPercentage.Should().Be(15.00m);
    }

    [Fact]
    public void CrrSlrPosition_Conventional_WhenSlrBelow13Percent_ShouldDetectSlrShortfall()
    {
        // NDTL = 10,000,000,000 BDT
        // 13.00% SLR requirement = 1,300,000,000 BDT
        // Maintained SLR = 1,100,000,000 BDT (11.00%) -> Shortfall of 200,000,000 BDT!
        var ndtl = new Money(10000000000m, Currency.BDT);
        var maintainedCrr = new Money(450000000m, Currency.BDT); // 4.5% > 3.5%
        var maintainedSlr = new Money(1100000000m, Currency.BDT);

        var pos = CrrSlrPosition.Calculate(ndtl, BankingType.Conventional, maintainedCrr, maintainedSlr);

        pos.HasCrrShortfall.Should().BeFalse();
        pos.HasSlrShortfall.Should().BeTrue();
        pos.ActualSlrPercentage.Should().Be(11.00m);
        pos.SlrShortfallOrSurplusAmount.Amount.Should().Be(-200000000m);
    }

    [Fact]
    public void CrrSlrPosition_Islamic_WhenSlrMeets5Point5Percent_ShouldShowNoShortfall()
    {
        // For Islamic banks, SLR is 5.50% (instead of 13.00%)
        // NDTL = 10,000,000,000 BDT -> Required SLR = 550,000,000 BDT
        // Maintained SLR = 600,000,000 BDT (6.00%)
        var ndtl = new Money(10000000000m, Currency.BDT);
        var maintainedCrr = new Money(400000000m, Currency.BDT);
        var maintainedSlr = new Money(600000000m, Currency.BDT);

        var pos = CrrSlrPosition.Calculate(ndtl, BankingType.Islamic, maintainedCrr, maintainedSlr);

        pos.HasCrrShortfall.Should().BeFalse();
        pos.HasSlrShortfall.Should().BeFalse();
        pos.SlrRequiredRate.Should().Be(5.50m);
        pos.ActualSlrPercentage.Should().Be(6.00m);
    }

    [Fact]
    public void LiquidityGapProfile_WhenShortTermDeficitExceeds10Percent_ShouldTriggerPrudentialAlert()
    {
        // 1-14 days bucket: Inflow 500M, Outflow 800M -> Net gap -300M (Deficit ratio = 300 / 800 = 37.5% > 10%)
        var bucketData = new List<(LiquidityBucket, decimal, decimal)>
        {
            (LiquidityBucket.Days1To14, 500000000m, 800000000m),
            (LiquidityBucket.Days15To28, 400000000m, 350000000m),
            (LiquidityBucket.Days29To90, 600000000m, 500000000m)
        };

        var profile = LiquidityGapProfile.Evaluate("BDT", bucketData);

        profile.HasShortTermDeficitAlert.Should().BeTrue();
        profile.Summary.Should().Contain("Prudential Alert: 1-14 days structural liquidity deficit");
        profile.Buckets.First().NetGap.Should().Be(-300000000m);
    }

    [Fact]
    public void LiquidityGapProfile_WhenProfileWithinTolerance_ShouldNotTriggerAlert()
    {
        // 1-14 days bucket: Inflow 750M, Outflow 800M -> Net gap -50M (Deficit ratio = 50 / 800 = 6.25% <= 10%)
        var bucketData = new List<(LiquidityBucket, decimal, decimal)>
        {
            (LiquidityBucket.Days1To14, 750000000m, 800000000m),
            (LiquidityBucket.Days15To28, 500000000m, 400000000m),
            (LiquidityBucket.Days29To90, 600000000m, 500000000m)
        };

        var profile = LiquidityGapProfile.Evaluate("BDT", bucketData);

        profile.HasShortTermDeficitAlert.Should().BeFalse();
        profile.Summary.Should().Contain("Normal liquidity profile within tolerance");
    }

    [Fact]
    public void TreasurySecurity_Hft_ExecutesDailyMtmRevaluation_CalculatesGainAndDifferential()
    {
        // Arrange: 91-Day T-Bill (100,000,000 BDT Face Value, bought at 97,500,000 BDT)
        var faceValue = new Money(100000000m, Currency.BDT);
        var bookValue = new Money(97500000m, Currency.BDT);
        var issueDate = new DateTime(2026, 6, 1);
        var maturityDate = issueDate.AddDays(91);

        var security = TreasurySecurity.Create(
            securityId: "BD0926011019",
            securityName: "91-Day Bangladesh Government Treasury Bill",
            securityType: TreasurySecurityType.TreasuryBill91D,
            classification: SecurityClassification.Hft,
            faceValue: faceValue,
            bookValue: bookValue,
            couponRate: 0.00m,
            purchaseYield: 10.25m,
            issueDate: issueDate,
            maturityDate: maturityDate);

        security.MarketValue.Amount.Should().Be(97500000m);
        security.UnrealizedMtmGainLoss.Amount.Should().Be(0m);

        // Act: Market yield drops, clean price rises to 98.20 BDT per 100 face value
        var valuationDate = issueDate.AddDays(15);
        decimal differential = security.ExecuteDailyMtmRevaluation(9.50m, 98.20m, valuationDate);

        // Assert: Market value = 100M * (98.20 / 100) = 98,200,000 BDT
        // Differential = 98.2M - 97.5M = 700,000 BDT Gain!
        security.MarketValue.Amount.Should().Be(98200000m);
        security.UnrealizedMtmGainLoss.Amount.Should().Be(700000m);
        differential.Should().Be(700000m);
        security.CleanPrice.Should().Be(98.20m);
        security.CurrentMarketYield.Should().Be(9.50m);
        security.LastMtmValuationDate.Should().Be(valuationDate);
    }

    [Fact]
    public void TreasurySecurity_Htm_WhenMtmAttempted_ShouldThrowRegulatoryViolation()
    {
        // Arrange: 10-Year Bangladesh Government Treasury Bond held to maturity
        var faceValue = new Money(500000000m, Currency.BDT);
        var bookValue = new Money(500000000m, Currency.BDT);
        var issueDate = new DateTime(2026, 1, 1);
        var maturityDate = issueDate.AddYears(10);

        var security = TreasurySecurity.Create(
            securityId: "BD0936101025",
            securityName: "10-Year Bangladesh Government Treasury Bond",
            securityType: TreasurySecurityType.TreasuryBond10Y,
            classification: SecurityClassification.Htm,
            faceValue: faceValue,
            bookValue: bookValue,
            couponRate: 12.50m,
            purchaseYield: 12.50m,
            issueDate: issueDate,
            maturityDate: maturityDate);

        // Act & Assert: Daily MTM prohibited on HTM securities (DOS Circular 05/2014)
        var act = () => security.ExecuteDailyMtmRevaluation(11.80m, 102.50m, issueDate.AddDays(30));
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*DOS Circular 05/2014*HTM (Held-To-Maturity) securities are carried at amortized cost*");
    }

    [Fact]
    public void MarketRiskCalculator_ParametricVaR99_ComputesCorrectValue()
    {
        // Portfolio value: 1,000,000,000 BDT (100 Crore), Annual Volatility: 12%, Holding: 1 day, Conf: 99%
        var result = MarketRiskCalculator.CalculateParametricVaR(
            portfolioValue: 1000000000m,
            annualVolatilityPercentage: 12.0m,
            holdingDays: 1,
            confidenceLevel: 0.99m);

        result.PortfolioValue.Should().Be(1000000000m);
        result.ConfidenceLevel.Should().Be(0.99m);
        result.HoldingDays.Should().Be(1);
        result.ValueAtRiskAmount.Should().BeGreaterThan(0m);
        result.ValueAtRiskPercentage.Should().BeGreaterThan(1.0m).And.BeLessThan(3.0m);
    }

    [Fact]
    public void MarketRiskCalculator_FxNetOpenPosition_CalculatesOverallNopAndDetectsBreach()
    {
        // USD: Long 30,000,000, Short 10,000,000 -> Net +20,000,000
        // EUR: Long 5,000,000, Short 12,000,000 -> Net -7,000,000
        // GBP: Long 4,000,000, Short 2,000,000 -> Net +2,000,000
        // Total Net Long = 20M + 2M = 22M
        // Total Net Short = 7M
        // Overall NOP = max(22M, 7M) = 22M USD equivalent
        var rawPositions = new List<(string Currency, decimal Long, decimal Short)>
        {
            ("USD", 30000000m, 10000000m),
            ("EUR", 5000000m, 12000000m),
            ("GBP", 4000000m, 2000000m)
        };

        // Act 1: Within 25M limit
        var okResult = MarketRiskCalculator.CalculateFxNetOpenPosition(rawPositions, approvedNopLimit: 25000000m);
        okResult.OverallNetOpenPosition.Should().Be(22000000m);
        okResult.HasNopLimitBreach.Should().BeFalse();
        okResult.UtilizationPercentage.Should().Be(88.00m);

        // Act 2: Exceeding 20M limit
        var breachResult = MarketRiskCalculator.CalculateFxNetOpenPosition(rawPositions, approvedNopLimit: 20000000m);
        breachResult.OverallNetOpenPosition.Should().Be(22000000m);
        breachResult.HasNopLimitBreach.Should().BeTrue();
        breachResult.UtilizationPercentage.Should().Be(110.00m);
    }

    [Fact]
    public void TreasuryDeal_FxSwap_AndOffMarketRate_EnforcesMidOfficeOverride()
    {
        var dealDate = new DateTime(2026, 5, 10);
        var nearDate = new DateTime(2026, 5, 12);
        var farDate = new DateTime(2026, 6, 12);

        // ExchangeRate 125.00 vs Benchmark 120.00 -> +4.17% variance (> 2.00% threshold) -> OffMarketVarianceAlert
        var deal = TreasuryDeal.CaptureByFrontOffice(
            "TR-SWAP-2026-001",
            TreasuryDealType.FxSwap,
            DealDirection.Buy,
            "SCBLBDDX",
            "Standard Chartered Bank",
            new Money(1_000_000m, Currency.USD),
            new Money(125_000_000m, Currency.BDT),
            exchangeRate: 125.00m,
            interestRate: 0m,
            dealDate: dealDate,
            valueDate: nearDate,
            frontOfficeDealerUserId: "DEALER_01",
            farValueDate: farDate,
            farExchangeRate: 126.25m,
            benchmarkMarketRate: 120.00m);

        deal.FarValueDate.Should().Be(farDate);
        deal.SwapPoints.Should().Be(1.25m);
        deal.FarSecondaryAmount!.Amount.Should().Be(126_250_000m);
        deal.OffMarketRateStatus.Should().Be(OffMarketRateStatus.OffMarketVarianceAlert);

        var actWithoutJustification = () => deal.VerifyByMidOffice("MID_01");
        actWithoutJustification.Should().Throw<InvalidOperationException>()
            .WithMessage("*Off-Market Rate Variance Alert*");

        deal.VerifyByMidOffice("MID_01", "Approved forward-hedged corporate client spread.");
        deal.OffMarketRateStatus.Should().Be(OffMarketRateStatus.AuthorizedWithJustification);

        deal.CancelDeal("MID_01", "Client cancelled underlying FX order");
        deal.Status.Should().Be(TreasuryDealStatus.Cancelled);
        deal.Mt392CancellationReference.Should().StartWith("MT392-");
    }

    [Fact]
    public void TreasurySecurity_Coupon_Reclassification_AndRedemption_Lifecycle()
    {
        var issueDate = new DateTime(2025, 1, 1);
        var maturityDate = new DateTime(2026, 1, 1);

        var bond = TreasurySecurity.Create(
            "BD0925011001",
            "1-Year Bangladesh Govt Bond",
            TreasurySecurityType.TreasuryBond5Y,
            SecurityClassification.Afs,
            new Money(100_000_000m, Currency.BDT),
            new Money(100_000_000m, Currency.BDT),
            couponRate: 10.00m,
            purchaseYield: 10.00m,
            issueDate: issueDate,
            maturityDate: maturityDate);

        var (gross, ait, net) = bond.PayCoupon(new DateTime(2025, 7, 1), daysInPeriod: 182, dayCountBase: 365, aitTaxRatePercent: 5.0m);
        gross.Should().Be(Math.Round(100_000_000m * 0.10m * (182m / 365m), 2));
        ait.Should().Be(Math.Round(gross * 0.05m, 2));
        net.Should().Be(gross - ait);
        bond.CumulativeCouponReceived.Amount.Should().Be(net);

        bond.ReclassifyPortfolio(SecurityClassification.Htm, "BB-DOS-2025-44", "ALCO approved hold-to-maturity restructuring.");
        bond.Classification.Should().Be(SecurityClassification.Htm);

        bond.RedeemAtMaturity(maturityDate);
        bond.IsRedeemed.Should().BeTrue();
        bond.CleanPrice.Should().Be(100.0000m);
    }

    [Fact]
    public void TreasuryDerivativeAndRepoContract_RepoAndIrsDifferential_ComputesAccurateAmounts()
    {
        var start = new DateTime(2026, 6, 1);
        var repoMaturity = new DateTime(2026, 6, 15); // 14 days

        var repo = TreasuryDerivativeAndRepoContract.CreateRepo(
            "REPO-2026-001",
            isReverseRepo: false,
            "BBHOBDDH",
            "Bangladesh Bank",
            new Money(90_000_000m, Currency.BDT),
            repoRate: 8.50m,
            startDate: start,
            repurchaseDate: repoMaturity,
            collateralIsin: "BD0926011019",
            collateralFaceValue: 100_000_000m,
            haircutPercentage: 5.0m,
            createdByUserId: "DEALER_01");

        decimal expectedInterest = Math.Round(90_000_000m * 0.085m * (14m / 365m), 2);
        repo.RepurchaseAmount!.Amount.Should().Be(90_000_000m + expectedInterest);
        repo.SettleRepurchase("BO_01");
        repo.Status.Should().Be(DerivativeContractStatus.Settled);

        var irs = TreasuryDerivativeAndRepoContract.CreateDerivative(
            "IRS-2026-001",
            TreasuryDealType.InterestRateSwap,
            DealDirection.Buy,
            "CITIUSTX",
            "Citibank N.A.",
            new Money(10_000_000m, Currency.USD),
            fixedRate: 4.50m,
            floatingBenchmark: "SOFR",
            dayCountBase: 360,
            startDate: start,
            maturityDate: start.AddDays(90),
            createdByUserId: "DEALER_01");

        irs.FixRateAndSettleDifferential(fixingRate: 4.00m, periodDays: 90, settledByUserId: "BO_01");
        // 10,000,000 * 0.50% * (90/360) = 12,500.00 USD
        irs.NetSettlementAmount!.Amount.Should().Be(12_500.00m);
        irs.SettlementDirection.Should().Be("FIXED_PAYER_PAYS");
    }
}
