using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Treasury;

/// <summary>
/// Treasury Deal Aggregate Root conforming to Bangladesh Bank BRPD Circular 12 (Module 6: Treasury).
/// Invariants:
/// 1. Three-tier segregation of duties: Front Office captures -> Mid Office verifies limits -> Back Office settles (BRPD 6.5.1-ii).
/// 2. FrontOfficeDealer != MidOfficeOfficer != BackOfficeSettlementOfficer (BRPD 6.5.4, 10.3.5-x).
/// 3. Deal cannot be settled in back office without mid-office verification sign-off (BRPD 6.5.1-ii).
/// 4. Value Date cannot be earlier than Deal Date.
/// </summary>
public sealed class TreasuryDeal : AggregateRoot<string>
{
    public string DealReference => Id;
    public TreasuryDealType Type { get; private set; }
    public DealDirection Direction { get; private set; }
    public string CounterpartyBankBic { get; private set; } = null!;
    public string CounterpartyName { get; private set; } = null!;
    public Money PrimaryAmount { get; private set; } = null!;
    public Money SecondaryAmount { get; private set; } = null!;
    public decimal ExchangeRate { get; private set; }
    public decimal InterestRate { get; private set; }
    public DateTime DealDate { get; private set; }
    public DateTime ValueDate { get; private set; }
    public TreasuryDealStatus Status { get; private set; }

    public string BranchCode { get; private set; } = "001";
    public string? SettlementVoucherNumber { get; private set; }
    public string? SecurityIsin { get; private set; }

    public string FrontOfficeDealerUserId { get; private set; } = null!;
    public string? MidOfficeRiskOfficerUserId { get; private set; }
    public DateTime? MidOfficeVerifiedAtUtc { get; private set; }
    public string? BackOfficeSettlementUserId { get; private set; }
    public DateTime? SettledAtUtc { get; private set; }

    // FX Swap Far Leg (BRPD 6.1.1-iii, 6.5.3-ii)
    public DateTime? FarValueDate { get; private set; }
    public decimal? FarExchangeRate { get; private set; }
    public decimal? SwapPoints { get; private set; }
    public Money? FarSecondaryAmount { get; private set; }

    // Off-Market Rate Control (BRPD 6.3.1-m)
    public OffMarketRateStatus OffMarketRateStatus { get; private set; } = OffMarketRateStatus.NormalMarketRate;
    public decimal? BenchmarkMarketRate { get; private set; }
    public decimal? OffMarketVariancePercent { get; private set; }
    public string? OffMarketOverrideJustification { get; private set; }

    // Amendment & Cancellation / Reversal (BRPD 6.2.3-i, 6.5.6, 6.5.42)
    public string? CancelledByUserId { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }
    public string? CancellationReason { get; private set; }
    public string? Mt392CancellationReference { get; private set; }

    // Parameterless constructor for EF Core ORM materialization
    private TreasuryDeal() : base(string.Empty) { }

    private TreasuryDeal(string dealReference) : base(dealReference) { }

    public static TreasuryDeal CaptureByFrontOffice(
        string dealReference,
        TreasuryDealType type,
        DealDirection direction,
        string counterpartyBankBic,
        string counterpartyName,
        Money primaryAmount,
        Money secondaryAmount,
        decimal exchangeRate,
        decimal interestRate,
        DateTime dealDate,
        DateTime valueDate,
        string frontOfficeDealerUserId,
        string branchCode = "001",
        string? securityIsin = null,
        DateTime? farValueDate = null,
        decimal? farExchangeRate = null,
        decimal? benchmarkMarketRate = null)
    {
        if (string.IsNullOrWhiteSpace(dealReference))
            throw new ArgumentException("Deal reference is required.", nameof(dealReference));
        if (string.IsNullOrWhiteSpace(counterpartyBankBic))
            throw new ArgumentException("Counterparty BIC is required.", nameof(counterpartyBankBic));
        if (string.IsNullOrWhiteSpace(counterpartyName))
            throw new ArgumentException("Counterparty name is required.", nameof(counterpartyName));
        if (string.IsNullOrWhiteSpace(frontOfficeDealerUserId))
            throw new ArgumentException("Front office dealer user ID is required.", nameof(frontOfficeDealerUserId));

        if (primaryAmount.Amount <= 0m || secondaryAmount.Amount <= 0m)
            throw new InvalidOperationException("Deal monetary amounts must be strictly positive.");

        if (valueDate.Date < dealDate.Date)
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 6.5.1]: Value date cannot be earlier than deal trade date.");

        DateTime? normalizedFarDate = null;
        decimal? swapPts = null;
        Money? farSecAmount = null;
        if (type == TreasuryDealType.FxSwap)
        {
            if (farValueDate.HasValue)
            {
                if (farValueDate.Value.Date <= valueDate.Date)
                    throw new InvalidOperationException("FX Swap far leg value date must be strictly after near leg value date.");
                normalizedFarDate = farValueDate.Value.Date;
                decimal effectiveFarRate = farExchangeRate ?? exchangeRate;
                swapPts = Math.Round(effectiveFarRate - exchangeRate, 6);
                farSecAmount = new Money(Math.Round(primaryAmount.Amount * effectiveFarRate, 2), secondaryAmount.Currency);
            }
        }

        var offMarketStatus = OffMarketRateStatus.NormalMarketRate;
        decimal? variancePct = null;
        if (benchmarkMarketRate.HasValue && benchmarkMarketRate.Value > 0m && exchangeRate > 0m)
        {
            variancePct = Math.Round(Math.Abs((exchangeRate - benchmarkMarketRate.Value) / benchmarkMarketRate.Value) * 100m, 4);
            if (variancePct.Value > 2.00m)
            {
                offMarketStatus = OffMarketRateStatus.OffMarketVarianceAlert;
            }
        }

        return new TreasuryDeal(dealReference.Trim())
        {
            Type = type,
            Direction = direction,
            CounterpartyBankBic = counterpartyBankBic.Trim().ToUpperInvariant(),
            CounterpartyName = counterpartyName.Trim(),
            PrimaryAmount = primaryAmount,
            SecondaryAmount = secondaryAmount,
            ExchangeRate = exchangeRate,
            InterestRate = interestRate,
            DealDate = dealDate.Date,
            ValueDate = valueDate.Date,
            Status = TreasuryDealStatus.CapturedByFrontOffice,
            FrontOfficeDealerUserId = frontOfficeDealerUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim(),
            SecurityIsin = securityIsin?.Trim().ToUpperInvariant(),
            FarValueDate = normalizedFarDate,
            FarExchangeRate = farExchangeRate,
            SwapPoints = swapPts,
            FarSecondaryAmount = farSecAmount,
            OffMarketRateStatus = offMarketStatus,
            BenchmarkMarketRate = benchmarkMarketRate,
            OffMarketVariancePercent = variancePct
        };
    }

    /// <summary>
    /// Mid-Office limit, counterparty exposure, and market risk verification.
    /// Invariant: MidOfficeOfficer != FrontOfficeDealer (BRPD 6.5.1-ii, 10.3.5-x).
    /// </summary>
    public void VerifyByMidOffice(string midOfficeOfficerUserId, string? offMarketOverrideJustification = null)
    {
        if (Status != TreasuryDealStatus.CapturedByFrontOffice)
            throw new InvalidOperationException($"Cannot perform mid-office verification for deal in status '{Status}'. Must be CapturedByFrontOffice.");

        if (string.IsNullOrWhiteSpace(midOfficeOfficerUserId))
            throw new ArgumentException("Mid office officer user ID is required.", nameof(midOfficeOfficerUserId));

        if (string.Equals(FrontOfficeDealerUserId, midOfficeOfficerUserId.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 6.5.1-ii, 10.3.5-x]: Front-office dealer cannot perform mid-office risk and limit verification.");

        if (OffMarketRateStatus == OffMarketRateStatus.OffMarketVarianceAlert)
        {
            if (string.IsNullOrWhiteSpace(offMarketOverrideJustification))
                throw new InvalidOperationException($"Regulatory Invariant Violation [BRPD 6.3.1-m]: Deal '{DealReference}' triggered an Off-Market Rate Variance Alert ({OffMarketVariancePercent:N2}% vs benchmark {BenchmarkMarketRate}). Mid-office override justification is mandatory.");

            OffMarketRateStatus = OffMarketRateStatus.AuthorizedWithJustification;
            OffMarketOverrideJustification = offMarketOverrideJustification.Trim();
        }

        MidOfficeRiskOfficerUserId = midOfficeOfficerUserId.Trim();
        MidOfficeVerifiedAtUtc = DateTime.UtcNow;
        Status = TreasuryDealStatus.VerifiedByMidOffice;
    }

    public void AmendBeforeSettlement(decimal newExchangeRate, decimal newInterestRate, DateTime newValueDate, string amendedByUserId)
    {
        if (Status is TreasuryDealStatus.SettledByBackOffice or TreasuryDealStatus.Cancelled)
            throw new InvalidOperationException($"Cannot amend deal in status '{Status}'.");
        if (string.IsNullOrWhiteSpace(amendedByUserId))
            throw new ArgumentException("Amended by user ID is required.", nameof(amendedByUserId));
        if (newValueDate.Date < DealDate.Date)
            throw new InvalidOperationException("Amended value date cannot be earlier than deal trade date.");
        if (newExchangeRate <= 0m)
            throw new ArgumentException("Exchange rate must be positive.", nameof(newExchangeRate));

        ExchangeRate = newExchangeRate;
        InterestRate = newInterestRate;
        ValueDate = newValueDate.Date;
        SecondaryAmount = new Money(Math.Round(PrimaryAmount.Amount * newExchangeRate, 2), SecondaryAmount.Currency);

        if (BenchmarkMarketRate.HasValue && BenchmarkMarketRate.Value > 0m)
        {
            OffMarketVariancePercent = Math.Round(Math.Abs((ExchangeRate - BenchmarkMarketRate.Value) / BenchmarkMarketRate.Value) * 100m, 4);
            OffMarketRateStatus = OffMarketVariancePercent.Value > 2.00m
                ? OffMarketRateStatus.OffMarketVarianceAlert
                : OffMarketRateStatus.NormalMarketRate;
        }

        // Require fresh Mid-Office verification after amendment
        Status = TreasuryDealStatus.CapturedByFrontOffice;
        MidOfficeRiskOfficerUserId = null;
        MidOfficeVerifiedAtUtc = null;
    }

    public void CancelDeal(string cancelledByUserId, string reason, string? mt392Ref = null)
    {
        if (Status == TreasuryDealStatus.Cancelled)
            throw new InvalidOperationException("Deal is already cancelled.");
        if (string.IsNullOrWhiteSpace(cancelledByUserId))
            throw new ArgumentException("Cancelled by user ID is required.", nameof(cancelledByUserId));
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Cancellation reason is required.", nameof(reason));

        CancelledByUserId = cancelledByUserId.Trim();
        CancelledAtUtc = DateTime.UtcNow;
        CancellationReason = reason.Trim();
        Mt392CancellationReference = string.IsNullOrWhiteSpace(mt392Ref)
            ? $"MT392-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..24].ToUpperInvariant()
            : mt392Ref.Trim().ToUpperInvariant();
        Status = TreasuryDealStatus.Cancelled;
    }

    /// <summary>
    /// Back-Office final settlement execution and payment release.
    /// Invariant: BackOfficeOfficer != FrontOfficeDealer AND BackOfficeOfficer != MidOfficeOfficer (BRPD 6.5.1-ii, 6.5.4).
    /// </summary>
    public void SettleByBackOffice(string backOfficeOfficerUserId, string? settlementVoucherNumber = null)
    {
        if (Status != TreasuryDealStatus.VerifiedByMidOffice)
            throw new InvalidOperationException($"Regulatory Invariant Violation [BRPD 6.5.1-ii, 6.5.4-ii]: Settlement is prohibited before mid-office risk and limit verification. Current status: '{Status}'.");

        if (string.IsNullOrWhiteSpace(backOfficeOfficerUserId))
            throw new ArgumentException("Back office settlement user ID is required.", nameof(backOfficeOfficerUserId));

        var backOfficeUser = backOfficeOfficerUserId.Trim();

        if (string.Equals(FrontOfficeDealerUserId, backOfficeUser, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 6.5.1-ii, 6.5.4-i]: Front-office dealer strictly prohibited from executing back-office settlement.");

        if (string.Equals(MidOfficeRiskOfficerUserId, backOfficeUser, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 6.5.1-ii, 6.5.4-i]: Mid-office risk officer strictly prohibited from executing back-office settlement.");

        BackOfficeSettlementUserId = backOfficeUser;
        SettledAtUtc = DateTime.UtcNow;
        SettlementVoucherNumber = settlementVoucherNumber?.Trim();
        Status = TreasuryDealStatus.SettledByBackOffice;
    }
}
