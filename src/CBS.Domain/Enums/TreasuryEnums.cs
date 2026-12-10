namespace CBS.Domain.Enums;

public enum TreasuryDealType
{
    FxSpot = 1,
    FxForward = 2,
    FxSwap = 3,
    CallMoneyBorrowing = 4,
    CallMoneyLending = 5,
    TermPlacement = 6,
    TermBorrowing = 7,
    TreasuryBillPurchase = 8,
    TreasuryBondPurchase = 9,
    Repo = 10,
    ReverseRepo = 11,
    InterestRateSwap = 12,
    ForwardRateAgreement = 13
}

public enum TreasuryDealStatus
{
    CapturedByFrontOffice = 1,
    VerifiedByMidOffice = 2,
    SettledByBackOffice = 3,
    Cancelled = 4
}

public enum DealDirection
{
    Buy = 1,
    Sell = 2,
    Borrow = 3,
    Lend = 4
}

public enum BankingType
{
    Conventional = 1,
    Islamic = 2
}

public enum LiquidityBucket
{
    Days1To14 = 1,
    Days15To28 = 2,
    Days29To90 = 3,
    Days91To180 = 4,
    Days181To365 = 5,
    Over1Year = 6
}

public enum TreasurySecurityType
{
    TreasuryBill91D = 1,
    TreasuryBill182D = 2,
    TreasuryBill364D = 3,
    TreasuryBond5Y = 4,
    TreasuryBond10Y = 5,
    TreasuryBond15Y = 6,
    TreasuryBond20Y = 7,
    IslamicSukuk = 8
}

public enum SecurityClassification
{
    Hft = 1, // Held for Trading (daily Mark-to-Market revaluation to reserve)
    Htm = 2, // Held to Maturity (amortized cost, exempt from daily MTM)
    Afs = 3  // Available for Sale
}

public enum NostroReconciliationStatus
{
    Unmatched = 1,
    MatchedAuto = 2,
    MatchedManual = 3,
    Provisioned = 4,
    Cancelled = 5
}

public enum TreasuryLimitType
{
    NetOpenPositionAggregate = 1,
    NetOpenPositionSingleCurrency = 2,
    DealerDaylight = 3,
    DealerOvernight = 4,
    DealerStopLoss = 5,
    CounterpartyCreditLine = 6
}

public enum ReserveType
{
    CashReserveRatio_CRR = 1,
    StatutoryLiquidityRatio_SLR = 2
}

public enum OffMarketRateStatus
{
    NormalMarketRate = 1,
    OffMarketVarianceAlert = 2,
    AuthorizedWithJustification = 3
}

public enum DerivativeContractStatus
{
    Active = 1,
    RateFixed = 2,
    Settled = 3,
    Matured = 4,
    Cancelled = 5
}
