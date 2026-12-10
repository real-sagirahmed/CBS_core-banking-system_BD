using CBS.Domain.Enums;

namespace CBS.Application.Treasury.DTOs;

public sealed record CaptureTreasuryDealRequest(
    string DealReference,
    TreasuryDealType Type,
    DealDirection Direction,
    string CounterpartyBankBic,
    string CounterpartyName,
    decimal PrimaryAmount,
    string PrimaryCurrency,
    decimal SecondaryAmount,
    string SecondaryCurrency,
    decimal ExchangeRate,
    decimal InterestRate,
    DateTime DealDate,
    DateTime ValueDate,
    string FrontOfficeDealerUserId,
    string BranchCode = "001",
    string? SecurityIsin = null,
    DateTime? FarValueDate = null,
    decimal? FarExchangeRate = null,
    decimal? BenchmarkMarketRate = null);

public sealed record VerifyMidOfficeDealRequest(
    string DealReference,
    string MidOfficeOfficerUserId,
    string? OffMarketOverrideJustification = null);

public sealed record AmendTreasuryDealRequest(
    decimal NewExchangeRate,
    decimal NewInterestRate,
    DateTime NewValueDate,
    string AmendedByUserId);

public sealed record CancelTreasuryDealRequest(
    string CancelledByUserId,
    string Reason,
    string? Mt392Reference = null);

public sealed record SettleBackOfficeDealRequest(
    string DealReference,
    string BackOfficeOfficerUserId);

public sealed record TreasuryDealResponse(
    string DealReference,
    string Type,
    string Direction,
    string CounterpartyBankBic,
    string CounterpartyName,
    decimal PrimaryAmount,
    string PrimaryCurrency,
    decimal SecondaryAmount,
    string SecondaryCurrency,
    decimal ExchangeRate,
    decimal InterestRate,
    DateTime DealDate,
    DateTime ValueDate,
    string Status,
    string FrontOfficeDealerUserId,
    string? MidOfficeRiskOfficerUserId,
    string? BackOfficeSettlementUserId,
    DateTime? SettledAtUtc,
    string BranchCode = "001",
    string? SettlementVoucherNumber = null,
    string? SecurityIsin = null,
    DateTime? FarValueDate = null,
    decimal? FarExchangeRate = null,
    decimal? SwapPoints = null,
    decimal? FarSecondaryAmount = null,
    string OffMarketRateStatus = "NormalMarketRate",
    decimal? OffMarketVariancePercent = null,
    string? Mt392CancellationReference = null);

public sealed record EvaluateCrrSlrRequest(
    decimal NdtlAmount,
    string Currency,
    BankingType BankingType,
    decimal MaintainedCrrCash,
    decimal MaintainedSlrSecurities);

public sealed record CrrSlrResponse(
    decimal NdtlAmount,
    string Currency,
    string BankingType,
    decimal CrrRequiredDailyRate,
    decimal ActualCrrPercentage,
    bool HasCrrShortfall,
    decimal CrrShortfallOrSurplusAmount,
    decimal SlrRequiredRate,
    decimal ActualSlrPercentage,
    bool HasSlrShortfall,
    decimal SlrShortfallOrSurplusAmount);

public sealed record LiquidityBucketInput(
    LiquidityBucket Bucket,
    decimal Inflow,
    decimal Outflow);

public sealed record EvaluateLiquidityGapRequest(
    string Currency,
    IReadOnlyList<LiquidityBucketInput> Buckets);

public sealed record LiquidityBucketOutput(
    string Bucket,
    decimal Inflows,
    decimal Outflows,
    decimal NetGap,
    decimal CumulativeGap);

public sealed record LiquidityGapResponse(
    string Currency,
    IReadOnlyList<LiquidityBucketOutput> Buckets,
    bool HasShortTermDeficitAlert,
    string Summary);

// --- Government Securities & Mark-to-Market (MTM) DTOs ---

public sealed record RegisterTreasurySecurityRequest(
    string SecurityId,
    string SecurityName,
    TreasurySecurityType SecurityType,
    SecurityClassification Classification,
    decimal FaceValue,
    decimal BookValue,
    string Currency,
    decimal CouponRate,
    decimal PurchaseYield,
    DateTime IssueDate,
    DateTime MaturityDate,
    string BranchCode = "001");

public sealed record TreasurySecurityResponseDto(
    string SecurityId,
    string SecurityName,
    string SecurityType,
    string Classification,
    decimal FaceValue,
    decimal BookValue,
    decimal MarketValue,
    string Currency,
    decimal CouponRate,
    decimal PurchaseYield,
    decimal CurrentMarketYield,
    decimal CleanPrice,
    DateTime IssueDate,
    DateTime MaturityDate,
    DateTime LastMtmValuationDate,
    decimal UnrealizedMtmGainLoss,
    string BranchCode);

public sealed record SecurityMarketQuoteDto(
    string SecurityId,
    decimal MarketYield,
    decimal CleanPrice);

public sealed record MtmRevaluationBatchRequest(
    string BranchCode = "001",
    string ValuerUserId = "TREASURY_RISK_01",
    IReadOnlyList<SecurityMarketQuoteDto>? Quotes = null);

public sealed record MtmSecurityResultDto(
    string SecurityId,
    string SecurityName,
    decimal OldMarketValue,
    decimal NewMarketValue,
    decimal MtmDifferential,
    string? VoucherNumber);

public sealed record MtmRevaluationBatchResponseDto(
    int TotalHftSecuritiesEvaluated,
    int TotalRevaluationVouchersPosted,
    decimal TotalNetMtmDifferential,
    IReadOnlyList<MtmSecurityResultDto> Results);

// --- Market Risk & Limits DTOs ---

public sealed record EvaluateParametricVaRRequest(
    decimal PortfolioValue,
    decimal AnnualVolatilityPercentage,
    int HoldingDays = 1,
    decimal ConfidenceLevel = 0.99m);

public sealed record ParametricVaRResponseDto(
    decimal PortfolioValue,
    decimal ConfidenceLevel,
    int HoldingDays,
    decimal AnnualVolatilityPercentage,
    decimal DailyVolatilityPercentage,
    decimal ValueAtRiskAmount,
    decimal ValueAtRiskPercentage);

public sealed record FxPositionInputDto(
    string Currency,
    decimal LongExposure,
    decimal ShortExposure);

public sealed record FxNetOpenPositionRequest(
    decimal ApprovedNopLimit,
    IReadOnlyList<FxPositionInputDto> Positions);

public sealed record FxCurrencyPositionDto(
    string Currency,
    decimal LongExposure,
    decimal ShortExposure,
    decimal NetExposure);

public sealed record FxNetOpenPositionResponseDto(
    decimal TotalNetLongExposure,
    decimal TotalNetShortExposure,
    decimal OverallNetOpenPosition,
    decimal ApprovedNopLimit,
    bool HasNopLimitBreach,
    decimal UtilizationPercentage,
    IReadOnlyList<FxCurrencyPositionDto> CurrencyBreakdown);

// --- Securities Lifecycle DTOs (BRPD 6.5.19, 6.5.21) ---

public sealed record PaySecurityCouponRequest(
    DateTime CouponDate,
    int DaysInPeriod,
    int DayCountBase = 365,
    decimal AitTaxRatePercent = 5.0m,
    string OfficerUserId = "TREASURY_BO_01");

public sealed record SecurityCouponPayoutResponse(
    string SecurityId,
    decimal GrossCoupon,
    decimal AitTax,
    decimal NetCoupon,
    decimal CumulativeCouponReceived,
    string VoucherNumber);

public sealed record RedeemSecurityRequest(
    DateTime RedemptionDate,
    string OfficerUserId = "TREASURY_BO_01");

public sealed record ReclassifySecurityPortfolioRequest(
    SecurityClassification NewClassification,
    string RegulatoryApprovalRef,
    string Reason);

// --- Repo / Reverse Repo, Derivatives (IRS/FRA) & Counterparty SSI DTOs ---

public sealed record CreateRepoContractRequest(
    string ContractReference,
    bool IsReverseRepo,
    string CounterpartyBankBic,
    string CounterpartyName,
    decimal PrincipalAmount,
    string Currency,
    decimal RepoRate,
    DateTime StartDate,
    DateTime RepurchaseDate,
    string CollateralIsin,
    decimal CollateralFaceValue,
    decimal HaircutPercentage,
    string CreatedByUserId,
    string BranchCode = "001");

public sealed record CreateDerivativeContractRequest(
    string ContractReference,
    TreasuryDealType ContractType,
    DealDirection Direction,
    string CounterpartyBankBic,
    string CounterpartyName,
    decimal NotionalPrincipal,
    string Currency,
    decimal FixedRate,
    string FloatingBenchmark,
    int DayCountBase,
    DateTime StartDate,
    DateTime MaturityDate,
    string CreatedByUserId,
    string BranchCode = "001");

public sealed record SettleRepoRequest(string SettledByUserId);

public sealed record FixAndSettleDerivativeRequest(
    decimal FixingRate,
    int PeriodDays,
    string SettledByUserId);

public sealed record TreasuryDerivativeAndRepoResponse(
    string ContractReference,
    string ContractType,
    string Direction,
    string CounterpartyBankBic,
    string CounterpartyName,
    decimal NotionalOrPrincipal,
    string Currency,
    decimal FixedOrRepoRate,
    string? FloatingBenchmark,
    decimal? FixedBenchmarkRate,
    int DayCountBase,
    DateTime StartDate,
    DateTime MaturityDate,
    string? CollateralIsin,
    decimal? CollateralFaceValue,
    decimal HaircutPercentage,
    decimal? RepurchaseAmount,
    decimal? NetSettlementAmount,
    string? SettlementDirection,
    string Status,
    string? VoucherNumber = null);

public sealed record UpsertCounterpartySsiRequest(
    string CounterpartyBankBic,
    string Currency,
    string CorrespondentBic,
    string NostroAccountNumber,
    string? RoutingInfo = null,
    bool IsDefault = true,
    string ApprovedByUserId = "TREASURY_ADMIN01");

public sealed record CounterpartySsiDto(
    Guid Id,
    string CounterpartyBankBic,
    string Currency,
    string CorrespondentBic,
    string NostroAccountNumber,
    string? RoutingInfo,
    bool IsDefault,
    bool IsActive,
    string ApprovedByUserId,
    DateTime UpdatedAtUtc);
