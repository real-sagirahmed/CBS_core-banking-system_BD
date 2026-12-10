using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Adc;

/// <summary>
/// Aggregate Root representing a Bangladesh Bank-licensed Agent Banking Outlet (BRPD Circular 12 Module 7.1-l).
/// Enforces real-time float balance checks, daily Cash-In/Cash-Out velocity limits, and commission accrual.
/// </summary>
public sealed class AgentOutlet : AggregateRoot<string>
{
    // ARCHITECTURAL INTENT: Agent Banking Real-Time Float & Limit Lock (BRPD 7.1-l, 7.2.1-v, vi).
    // Agent Cash-In must strictly deduct from pre-funded agent float; Cash-Out must not exceed MaxFloatCap.

    public string AgentId => Id;
    public string AgentName { get; private set; } = null!;
    public string OutletCode { get; private set; } = null!;
    public string MotherBranchCode { get; private set; } = null!;
    public string District { get; private set; } = null!;
    public string NidNumber { get; private set; } = null!;
    public string TradeLicenseNo { get; private set; } = null!;
    public AccountNumber FloatAccountNumber { get; private set; } = null!;
    public decimal CurrentFloatBalance { get; private set; }
    public decimal MaxFloatCap { get; private set; }
    public decimal SingleTransactionLimit { get; private set; }
    public decimal DailyCashInLimit { get; private set; }
    public decimal DailyCashOutLimit { get; private set; }
    public decimal DailyCashInUsed { get; private set; }
    public decimal DailyCashOutUsed { get; private set; }
    public DateOnly LastLimitResetDate { get; private set; }
    public int CommissionRateBps { get; private set; }
    public decimal TotalAccruedCommission { get; private set; }
    public bool RequireBiometricOrOtp { get; private set; }
    public AgentOutletStatus Status { get; private set; }
    public string? SuspensionReason { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private AgentOutlet() : base(string.Empty) { }

    public AgentOutlet(
        string agentId,
        string agentName,
        string outletCode,
        string motherBranchCode,
        string district,
        string nidNumber,
        string tradeLicenseNo,
        AccountNumber floatAccountNumber,
        decimal initialFloatBalance,
        decimal maxFloatCap,
        decimal singleTransactionLimit,
        decimal dailyCashInLimit,
        decimal dailyCashOutLimit,
        int commissionRateBps = 25,
        bool requireBiometricOrOtp = true) : base(agentId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(agentId))
            throw new ArgumentException("Agent ID is required.", nameof(agentId));
        if (string.IsNullOrWhiteSpace(agentName))
            throw new ArgumentException("Agent Name is required.", nameof(agentName));
        if (string.IsNullOrWhiteSpace(outletCode))
            throw new ArgumentException("Outlet Code is required.", nameof(outletCode));
        if (string.IsNullOrWhiteSpace(motherBranchCode))
            throw new ArgumentException("Mother Branch Code is required.", nameof(motherBranchCode));
        if (initialFloatBalance < 0)
            throw new ArgumentException("Initial float balance cannot be negative.", nameof(initialFloatBalance));
        if (maxFloatCap <= 0 || initialFloatBalance > maxFloatCap)
            throw new ArgumentException("Max float cap must be positive and >= initial float balance.", nameof(maxFloatCap));
        if (singleTransactionLimit <= 0)
            throw new ArgumentException("Single transaction limit must be positive.", nameof(singleTransactionLimit));
        if (dailyCashInLimit <= 0 || dailyCashOutLimit <= 0)
            throw new ArgumentException("Daily Cash-In and Cash-Out limits must be positive.");
        if (commissionRateBps < 0 || commissionRateBps > 500)
            throw new ArgumentException("Commission rate bps must be between 0 and 500.", nameof(commissionRateBps));

        AgentName = agentName.Trim();
        OutletCode = outletCode.Trim().ToUpperInvariant();
        MotherBranchCode = motherBranchCode.Trim().ToUpperInvariant();
        District = district.Trim();
        NidNumber = nidNumber.Trim();
        TradeLicenseNo = tradeLicenseNo.Trim();
        FloatAccountNumber = floatAccountNumber;
        CurrentFloatBalance = initialFloatBalance;
        MaxFloatCap = maxFloatCap;
        SingleTransactionLimit = singleTransactionLimit;
        DailyCashInLimit = dailyCashInLimit;
        DailyCashOutLimit = dailyCashOutLimit;
        DailyCashInUsed = 0m;
        DailyCashOutUsed = 0m;
        LastLimitResetDate = DateOnly.FromDateTime(DateTime.UtcNow);
        CommissionRateBps = commissionRateBps;
        TotalAccruedCommission = 0m;
        RequireBiometricOrOtp = requireBiometricOrOtp;
        Status = AgentOutletStatus.Active;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public decimal ProcessCashIn(decimal amount, DateOnly businessDate)
    {
        EnsureOperational(amount, businessDate);

        if (DailyCashInUsed + amount > DailyCashInLimit)
            throw new InvalidOperationException($"Agent outlet '{OutletCode}' daily Cash-In limit ({DailyCashInLimit:N2}) exceeded.");
        if (CurrentFloatBalance < amount)
            throw new InvalidOperationException($"Agent outlet '{OutletCode}' has insufficient float balance ({CurrentFloatBalance:N2}) for Cash-In of {amount:N2}.");

        CurrentFloatBalance -= amount;
        DailyCashInUsed += amount;

        var commission = Math.Round(amount * CommissionRateBps / 10000m, 2, MidpointRounding.AwayFromZero);
        TotalAccruedCommission += commission;
        return commission;
    }

    public decimal ProcessCashOut(decimal amount, DateOnly businessDate)
    {
        EnsureOperational(amount, businessDate);

        if (DailyCashOutUsed + amount > DailyCashOutLimit)
            throw new InvalidOperationException($"Agent outlet '{OutletCode}' daily Cash-Out limit ({DailyCashOutLimit:N2}) exceeded.");
        if (CurrentFloatBalance + amount > MaxFloatCap)
            throw new InvalidOperationException($"Agent outlet '{OutletCode}' max float cap ({MaxFloatCap:N2}) exceeded.");

        CurrentFloatBalance += amount;
        DailyCashOutUsed += amount;

        var commission = Math.Round(amount * CommissionRateBps / 10000m, 2, MidpointRounding.AwayFromZero);
        TotalAccruedCommission += commission;
        return commission;
    }

    public void ReplenishFloat(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Replenishment amount must be positive.", nameof(amount));
        if (CurrentFloatBalance + amount > MaxFloatCap)
            throw new InvalidOperationException($"Float replenishment exceeds max float cap ({MaxFloatCap:N2}).");

        CurrentFloatBalance += amount;
    }

    public void Suspend(string reason)
    {
        if (Status == AgentOutletStatus.Terminated)
            throw new InvalidOperationException("Cannot suspend a terminated agent outlet.");
        Status = AgentOutletStatus.Suspended;
        SuspensionReason = reason.Trim();
    }

    public void Activate()
    {
        if (Status == AgentOutletStatus.Terminated)
            throw new InvalidOperationException("Cannot activate a terminated agent outlet.");
        Status = AgentOutletStatus.Active;
        SuspensionReason = null;
    }

    private void EnsureOperational(decimal amount, DateOnly businessDate)
    {
        if (Status != AgentOutletStatus.Active)
            throw new InvalidOperationException($"Agent outlet '{OutletCode}' is in '{Status}' status.");
        if (amount <= 0)
            throw new ArgumentException("Transaction amount must be positive.", nameof(amount));
        if (amount > SingleTransactionLimit)
            throw new InvalidOperationException($"Transaction amount {amount:N2} exceeds agent single transaction limit ({SingleTransactionLimit:N2}).");

        if (businessDate > LastLimitResetDate)
        {
            DailyCashInUsed = 0m;
            DailyCashOutUsed = 0m;
            LastLimitResetDate = businessDate;
        }
    }
}
