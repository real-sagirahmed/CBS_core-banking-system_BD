using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Treasury;

// ARCHITECTURAL INTENT: Repo/Reverse Repo & Derivative Contract Aggregate Root (IRS / FRA)
// conforming to Bangladesh Bank BRPD Circular No. 12 (Modules 6.1.4-i, 6.1.4-ii, 6.1.4-v, 6.5.25, 6.5.26).
public sealed class TreasuryDerivativeAndRepoContract : AggregateRoot<string>
{
    public string ContractReference => Id;
    public TreasuryDealType ContractType { get; private set; }
    public DealDirection Direction { get; private set; }
    public string CounterpartyBankBic { get; private set; } = null!;
    public string CounterpartyName { get; private set; } = null!;
    public Money NotionalOrPrincipal { get; private set; } = null!;
    public decimal FixedOrRepoRate { get; private set; }
    public string? FloatingBenchmark { get; private set; }
    public decimal? FixedBenchmarkRate { get; private set; }
    public int DayCountBase { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime MaturityDate { get; private set; }

    // Repo / Reverse Repo specific
    public string? CollateralIsin { get; private set; }
    public decimal? CollateralFaceValue { get; private set; }
    public decimal HaircutPercentage { get; private set; }
    public Money? RepurchaseAmount { get; private set; }

    // Settlement & Rate Fixing
    public Money? NetSettlementAmount { get; private set; }
    public string? SettlementDirection { get; private set; }
    public DerivativeContractStatus Status { get; private set; }
    public string BranchCode { get; private set; } = "001";
    public string CreatedByUserId { get; private set; } = null!;
    public string? SettledByUserId { get; private set; }
    public DateTime? SettledAtUtc { get; private set; }

    private TreasuryDerivativeAndRepoContract() : base(string.Empty) { }
    private TreasuryDerivativeAndRepoContract(string contractReference) : base(contractReference) { }

    public static TreasuryDerivativeAndRepoContract CreateRepo(
        string contractReference,
        bool isReverseRepo,
        string counterpartyBankBic,
        string counterpartyName,
        Money principalAmount,
        decimal repoRate,
        DateTime startDate,
        DateTime repurchaseDate,
        string collateralIsin,
        decimal collateralFaceValue,
        decimal haircutPercentage,
        string createdByUserId,
        string branchCode = "001")
    {
        ValidateCommon(contractReference, counterpartyBankBic, counterpartyName, principalAmount, startDate, repurchaseDate, createdByUserId);

        if (string.IsNullOrWhiteSpace(collateralIsin))
            throw new ArgumentException("Collateral ISIN is required for Repo/Reverse Repo.", nameof(collateralIsin));
        if (collateralFaceValue <= 0m)
            throw new ArgumentException("Collateral face value must be positive.", nameof(collateralFaceValue));
        if (haircutPercentage < 0m || haircutPercentage >= 100m)
            throw new ArgumentException("Haircut percentage must be between 0 and 100.", nameof(haircutPercentage));

        decimal eligibleCollateral = collateralFaceValue * (1m - (haircutPercentage / 100m));
        if (principalAmount.Amount > eligibleCollateral)
            throw new InvalidOperationException($"Repo principal ({principalAmount.Amount:N2}) exceeds haircut-adjusted collateral value ({eligibleCollateral:N2}).");

        int tenorDays = Math.Max(1, (repurchaseDate.Date - startDate.Date).Days);
        decimal interest = Math.Round(principalAmount.Amount * (repoRate / 100m) * (tenorDays / 365m), 2);
        var repurchaseMoney = new Money(principalAmount.Amount + interest, principalAmount.Currency);

        return new TreasuryDerivativeAndRepoContract(contractReference.Trim().ToUpperInvariant())
        {
            ContractType = isReverseRepo ? TreasuryDealType.ReverseRepo : TreasuryDealType.Repo,
            Direction = isReverseRepo ? DealDirection.Lend : DealDirection.Borrow,
            CounterpartyBankBic = counterpartyBankBic.Trim().ToUpperInvariant(),
            CounterpartyName = counterpartyName.Trim(),
            NotionalOrPrincipal = principalAmount,
            FixedOrRepoRate = repoRate,
            DayCountBase = 365,
            StartDate = startDate.Date,
            MaturityDate = repurchaseDate.Date,
            CollateralIsin = collateralIsin.Trim().ToUpperInvariant(),
            CollateralFaceValue = collateralFaceValue,
            HaircutPercentage = haircutPercentage,
            RepurchaseAmount = repurchaseMoney,
            Status = DerivativeContractStatus.Active,
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim(),
            CreatedByUserId = createdByUserId.Trim()
        };
    }

    public static TreasuryDerivativeAndRepoContract CreateDerivative(
        string contractReference,
        TreasuryDealType contractType,
        DealDirection direction,
        string counterpartyBankBic,
        string counterpartyName,
        Money notionalPrincipal,
        decimal fixedRate,
        string floatingBenchmark,
        int dayCountBase,
        DateTime startDate,
        DateTime maturityDate,
        string createdByUserId,
        string branchCode = "001")
    {
        if (contractType is not (TreasuryDealType.InterestRateSwap or TreasuryDealType.ForwardRateAgreement))
            throw new ArgumentException("Contract type must be InterestRateSwap or ForwardRateAgreement.", nameof(contractType));

        ValidateCommon(contractReference, counterpartyBankBic, counterpartyName, notionalPrincipal, startDate, maturityDate, createdByUserId);

        if (string.IsNullOrWhiteSpace(floatingBenchmark))
            throw new ArgumentException("Floating benchmark (e.g. SOFR, TBILL-91D) is required.", nameof(floatingBenchmark));
        if (dayCountBase is not (360 or 364 or 365 or 366))
            throw new ArgumentException("Day count base must be 360, 364, 365, or 366.", nameof(dayCountBase));

        return new TreasuryDerivativeAndRepoContract(contractReference.Trim().ToUpperInvariant())
        {
            ContractType = contractType,
            Direction = direction,
            CounterpartyBankBic = counterpartyBankBic.Trim().ToUpperInvariant(),
            CounterpartyName = counterpartyName.Trim(),
            NotionalOrPrincipal = notionalPrincipal,
            FixedOrRepoRate = fixedRate,
            FloatingBenchmark = floatingBenchmark.Trim().ToUpperInvariant(),
            DayCountBase = dayCountBase,
            StartDate = startDate.Date,
            MaturityDate = maturityDate.Date,
            Status = DerivativeContractStatus.Active,
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim(),
            CreatedByUserId = createdByUserId.Trim()
        };
    }

    public void SettleRepurchase(string settledByUserId)
    {
        if (ContractType is not (TreasuryDealType.Repo or TreasuryDealType.ReverseRepo))
            throw new InvalidOperationException("Repurchase settlement is only valid for Repo/Reverse Repo contracts.");
        if (Status != DerivativeContractStatus.Active)
            throw new InvalidOperationException($"Cannot settle repurchase from status '{Status}'.");
        if (string.IsNullOrWhiteSpace(settledByUserId))
            throw new ArgumentException("Settled by user ID is required.", nameof(settledByUserId));

        NetSettlementAmount = RepurchaseAmount!;
        SettlementDirection = ContractType == TreasuryDealType.Repo ? "PAY_REPURCHASE" : "RECEIVE_REPURCHASE";
        SettledByUserId = settledByUserId.Trim();
        SettledAtUtc = DateTime.UtcNow;
        Status = DerivativeContractStatus.Settled;
    }

    public void FixRateAndSettleDifferential(decimal fixingRate, int periodDays, string settledByUserId)
    {
        if (ContractType is not (TreasuryDealType.InterestRateSwap or TreasuryDealType.ForwardRateAgreement))
            throw new InvalidOperationException("Rate fixing is only valid for IRS/FRA contracts.");
        if (Status != DerivativeContractStatus.Active)
            throw new InvalidOperationException($"Cannot fix and settle contract in status '{Status}'.");
        if (periodDays <= 0)
            throw new ArgumentException("Period days must be positive.", nameof(periodDays));
        if (string.IsNullOrWhiteSpace(settledByUserId))
            throw new ArgumentException("Settled by user ID is required.", nameof(settledByUserId));

        FixedBenchmarkRate = fixingRate;
        decimal rateDiff = FixedOrRepoRate - fixingRate;
        decimal differential = Math.Round(Math.Abs(NotionalOrPrincipal.Amount * (rateDiff / 100m) * (periodDays / (decimal)DayCountBase)), 2);

        NetSettlementAmount = new Money(differential, NotionalOrPrincipal.Currency);
        SettlementDirection = rateDiff >= 0m ? "FIXED_PAYER_PAYS" : "FLOATING_PAYER_PAYS";
        SettledByUserId = settledByUserId.Trim();
        SettledAtUtc = DateTime.UtcNow;
        Status = DerivativeContractStatus.Settled;
    }

    private static void ValidateCommon(
        string contractReference,
        string counterpartyBankBic,
        string counterpartyName,
        Money principal,
        DateTime startDate,
        DateTime maturityDate,
        string createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(contractReference))
            throw new ArgumentException("Contract reference is required.", nameof(contractReference));
        if (string.IsNullOrWhiteSpace(counterpartyBankBic))
            throw new ArgumentException("Counterparty BIC is required.", nameof(counterpartyBankBic));
        if (string.IsNullOrWhiteSpace(counterpartyName))
            throw new ArgumentException("Counterparty name is required.", nameof(counterpartyName));
        if (string.IsNullOrWhiteSpace(createdByUserId))
            throw new ArgumentException("Created by user ID is required.", nameof(createdByUserId));
        ArgumentNullException.ThrowIfNull(principal);
        if (principal.Amount <= 0m)
            throw new ArgumentException("Principal/Notional must be positive.", nameof(principal));
        if (maturityDate.Date <= startDate.Date)
            throw new InvalidOperationException("Maturity/Repurchase date must be strictly after start date.");
    }
}
