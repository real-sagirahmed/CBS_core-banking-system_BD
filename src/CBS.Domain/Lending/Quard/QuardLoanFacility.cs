// ARCHITECTURAL INTENT: Quard Financing Facility Aggregate Root
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.3 (Clauses 4.3.1 - 4.3.13)
// and Central Bank Guidelines for Islamic Banking.
// Enforces:
// 1. Strict 0.00% interest and profit rate invariant (BRPD 4.3.4-i).
// 2. Actual documented administrative cost charging only (BRPD 4.3.10).
// 3. Progressive tranche disbursements strictly bounded by Sanction Limit (BRPD 4.3.2).
// 4. Standing Instruction (SI) monthly auto-repayment schedule generation and realization (BRPD 4.3.3).
// 5. 0.00% prepayment penalty on premature payoff / early redemption (BRPD 4.3.7).
// 6. Part-settlement restructuring: Tenor reduction (Keep Installment) vs Installment reduction (Keep Tenor) (BRPD 4.3.8).
// 7. Delinquency aging, DPD bucket classification, and Ta'widh routing strictly to Shariah Charity Suspense (BRPD 4.3.6, 4.3.9).
// 8. Sub-type collateral linkage: QTDR (Deposit Lien), QHG (Mortgage MV/FSV), QPF, QBF, QACA (BRPD 4.3.1, 4.3.13).

using System;
using System.Collections.Generic;
using System.Linq;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Lending.Quard;

public class QuardLoanFacility : AggregateRoot<AccountNumber>
{
    private readonly List<QuardTranche> _tranches = new();
    private readonly List<QuardRepaymentScheduleItem> _scheduleItems = new();
    private readonly List<QuardPartSettlementRecord> _partSettlementRecords = new();

    public CifNumber Cif { get; private set; }
    public string BranchCode { get; private set; }
    public QuardLoanType QuardType { get; private set; }
    public QuardFacilityStatus Status { get; private set; }

    public Money SanctionLimit { get; private set; }
    public Money DisbursedAmount { get; private set; }
    public Money OutstandingPrincipal { get; private set; }

    // Strict 0.00% invariant (BRPD 4.3.4-i)
    public decimal InterestRate { get; private set; } = 0.00m;
    public decimal ProfitRate { get; private set; } = 0.00m;

    // Actual Administrative Fee (BRPD 4.3.10)
    public Money ActualAdministrativeFee { get; private set; }
    public Money PaidAdministrativeFee { get; private set; }

    // Ta'widh Late Compensation (BRPD 4.3.6, 4.3.9 - Strictly for Shariah Charity Suspense)
    public Money AccruedTaWidhCharity { get; private set; }
    public Money PaidTaWidhCharity { get; private set; }

    public int TenureMonths { get; private set; }
    public int RemainingTenorMonths { get; private set; }
    public Money MonthlyInstallmentAmount { get; private set; }

    public DateOnly SanctionDate { get; private set; }
    public DateOnly MaturityDate { get; private set; }
    public DateOnly FirstInstallmentDate { get; private set; }

    public string RepaymentSourceAccountNumber { get; private set; }
    public QuardCollateralSecurity CollateralSecurity { get; private set; }

    public string PurposeCode { get; private set; }
    public string MisSectorCode { get; private set; }

    // Provisioning & Classification (BRPD 4.3.6)
    public int DaysPastDue { get; private set; }
    public LoanClassificationGrade ClassificationStatus { get; private set; }
    public Money RequiredProvisionAmount { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? ClosedAtUtc { get; private set; }

    public IReadOnlyList<QuardTranche> Tranches => _tranches.AsReadOnly();
    public IReadOnlyList<QuardRepaymentScheduleItem> ScheduleItems => _scheduleItems.AsReadOnly();
    public IReadOnlyList<QuardPartSettlementRecord> PartSettlementRecords => _partSettlementRecords.AsReadOnly();

#pragma warning disable CS8618
    protected QuardLoanFacility() : base(null!) { }
#pragma warning restore CS8618

    public QuardLoanFacility(
        AccountNumber accountNumber,
        CifNumber cif,
        string branchCode,
        QuardLoanType quardType,
        Money sanctionLimit,
        Money actualAdministrativeFee,
        int tenureMonths,
        DateOnly sanctionDate,
        DateOnly firstInstallmentDate,
        string repaymentSourceAccountNumber,
        QuardCollateralSecurity collateralSecurity,
        string purposeCode,
        string misSectorCode) : base(accountNumber ?? throw new ArgumentNullException(nameof(accountNumber)))
    {
        Cif = cif ?? throw new ArgumentNullException(nameof(cif));
        if (string.IsNullOrWhiteSpace(branchCode))
            throw new ArgumentException("Branch code required.", nameof(branchCode));
        SanctionLimit = sanctionLimit ?? throw new ArgumentNullException(nameof(sanctionLimit));
        ActualAdministrativeFee = actualAdministrativeFee ?? throw new ArgumentNullException(nameof(actualAdministrativeFee));
        CollateralSecurity = collateralSecurity ?? throw new ArgumentNullException(nameof(collateralSecurity));

        if (sanctionLimit.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidSanctionLimitInvariant",
                "BRPD 4.3.1",
                "Quard sanction limit must be strictly positive.");
        }

        if (actualAdministrativeFee.Amount < 0)
        {
            throw new InvariantViolationException(
                "NegativeAdminFeeForbiddenInvariant",
                "BRPD 4.3.10",
                "Actual administrative fee cannot be negative.");
        }

        if (tenureMonths <= 0)
        {
            throw new InvariantViolationException(
                "InvalidTenorInvariant",
                "BRPD 4.3.1",
                "Quard facility tenor must be at least 1 month.");
        }

        if (string.IsNullOrWhiteSpace(repaymentSourceAccountNumber))
        {
            throw new InvariantViolationException(
                "MissingRepaymentSourceAccountInvariant",
                "BRPD 4.3.3",
                "Repayment source account number is required for Standing Instruction processing.");
        }

        if (collateralSecurity.QuardType != quardType)
        {
            throw new InvariantViolationException(
                "CollateralTypeMismatchInvariant",
                "BRPD 4.3.13",
                $"Collateral security type '{collateralSecurity.QuardType}' does not match facility type '{quardType}'.");
        }

        BranchCode = branchCode.Trim();
        QuardType = quardType;
        Status = QuardFacilityStatus.Approved;
        DisbursedAmount = Money.Zero(sanctionLimit.Currency);
        OutstandingPrincipal = Money.Zero(sanctionLimit.Currency);

        InterestRate = 0.00m;
        ProfitRate = 0.00m;

        PaidAdministrativeFee = Money.Zero(sanctionLimit.Currency);
        AccruedTaWidhCharity = Money.Zero(sanctionLimit.Currency);
        PaidTaWidhCharity = Money.Zero(sanctionLimit.Currency);

        TenureMonths = tenureMonths;
        RemainingTenorMonths = tenureMonths;
        MonthlyInstallmentAmount = Money.Zero(sanctionLimit.Currency);

        SanctionDate = sanctionDate;
        FirstInstallmentDate = firstInstallmentDate;
        MaturityDate = firstInstallmentDate.AddMonths(tenureMonths);

        RepaymentSourceAccountNumber = repaymentSourceAccountNumber.Trim();
        PurposeCode = string.IsNullOrWhiteSpace(purposeCode) ? "QUARD_GEN" : purposeCode.Trim();
        MisSectorCode = string.IsNullOrWhiteSpace(misSectorCode) ? "ISLAMIC_RETAIL" : misSectorCode.Trim();

        DaysPastDue = 0;
        ClassificationStatus = LoanClassificationGrade.Standard;
        RequiredProvisionAmount = Money.Zero(sanctionLimit.Currency);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public QuardTranche DisburseTranche(
        Money amount,
        DateOnly disbursementDate,
        string disbursedByUserId,
        string disbursedToAccountNumber,
        string? remarks = null)
    {
        if (Status == QuardFacilityStatus.Closed || Status == QuardFacilityStatus.PaidOff)
        {
            throw new InvariantViolationException(
                "DisbursementOnClosedFacilityInvariant",
                "BRPD 4.3.2",
                $"Cannot disburse to a {Status} Quard facility.");
        }

        ArgumentNullException.ThrowIfNull(amount);
        if (amount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidDisbursementAmountInvariant",
                "BRPD 4.3.2",
                "Disbursement tranche amount must be strictly positive.");
        }

        if (DisbursedAmount + amount > SanctionLimit)
        {
            throw new InvariantViolationException(
                "QuardSanctionLimitExceededInvariant",
                "BRPD 4.3.2",
                $"Total disbursement ({(DisbursedAmount + amount).Amount:N2}) cannot exceed Sanction Limit ({SanctionLimit.Amount:N2}).");
        }

        var tranche = new QuardTranche(
            Guid.NewGuid(),
            Id,
            _tranches.Count + 1,
            amount,
            disbursementDate,
            disbursedByUserId,
            disbursedToAccountNumber,
            remarks);

        _tranches.Add(tranche);
        DisbursedAmount += amount;
        OutstandingPrincipal += amount;
        Status = QuardFacilityStatus.Active;

        RegenerateRepaymentSchedule(disbursementDate);
        return tranche;
    }

    public void RegenerateRepaymentSchedule(DateOnly referenceDate)
    {
        _scheduleItems.Clear();

        if (OutstandingPrincipal.Amount <= 0 || RemainingTenorMonths <= 0)
        {
            MonthlyInstallmentAmount = Money.Zero(SanctionLimit.Currency);
            return;
        }

        var principalPerMonth = Math.Round(OutstandingPrincipal.Amount / RemainingTenorMonths, 2);
        MonthlyInstallmentAmount = new Money(principalPerMonth, SanctionLimit.Currency);

        var currentPrincipal = OutstandingPrincipal;
        var unpaidFee = ActualAdministrativeFee - PaidAdministrativeFee;
        var feePerMonth = unpaidFee.Amount > 0 ? Math.Round(unpaidFee.Amount / RemainingTenorMonths, 2) : 0m;

        for (int i = 1; i <= RemainingTenorMonths; i++)
        {
            var dueDate = FirstInstallmentDate.AddMonths(i - 1);
            if (dueDate < referenceDate)
            {
                dueDate = referenceDate.AddMonths(i);
            }

            var pDue = (i == RemainingTenorMonths)
                ? currentPrincipal.Amount
                : principalPerMonth;

            var fDue = (i == RemainingTenorMonths)
                ? (unpaidFee.Amount - (feePerMonth * (RemainingTenorMonths - 1)))
                : feePerMonth;

            var principalDueMoney = new Money(pDue, SanctionLimit.Currency);
            var feeDueMoney = new Money(Math.Max(0m, fDue), SanctionLimit.Currency);
            var closingPrincipal = currentPrincipal - principalDueMoney;

            var item = new QuardRepaymentScheduleItem(
                Guid.NewGuid(),
                Id,
                i,
                dueDate,
                currentPrincipal,
                principalDueMoney,
                feeDueMoney,
                closingPrincipal);

            _scheduleItems.Add(item);
            currentPrincipal = closingPrincipal;
        }

        MaturityDate = _scheduleItems.Count > 0 ? _scheduleItems[^1].DueDate : FirstInstallmentDate.AddMonths(RemainingTenorMonths);
    }

    public (Money FeePaid, Money TaWidhPaid, Money PrincipalPaid) ProcessStandingInstructionRepayment(
        Money collectedAmount,
        DateOnly paymentDate)
    {
        ArgumentNullException.ThrowIfNull(collectedAmount);
        if (collectedAmount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidRepaymentAmountInvariant",
                "BRPD 4.3.3",
                "Repayment amount must be strictly positive.");
        }

        if (Status == QuardFacilityStatus.Closed || Status == QuardFacilityStatus.PaidOff)
        {
            throw new InvariantViolationException(
                "RepaymentOnSettledFacilityInvariant",
                "BRPD 4.3.3",
                $"Cannot process repayment on a {Status} Quard facility.");
        }

        var availableFeePayment = new Money(
            Math.Min(collectedAmount.Amount, (ActualAdministrativeFee - PaidAdministrativeFee).Amount),
            SanctionLimit.Currency);

        var remainingAfterFee = collectedAmount - availableFeePayment;

        // 2. Ta'widh Charity Penalty
        var unpaidTaWidh = AccruedTaWidhCharity - PaidTaWidhCharity;
        var availableTaWidhPayment = new Money(
            Math.Min(remainingAfterFee.Amount, unpaidTaWidh.Amount),
            SanctionLimit.Currency);

        var remainingAfterTaWidh = remainingAfterFee - availableTaWidhPayment;

        // 3. Principal
        var availablePrincipalPayment = remainingAfterTaWidh;

        // Apply across schedule items
        var initialFee = availableFeePayment;
        var initialPrincipal = availablePrincipalPayment;

        foreach (var item in _scheduleItems.Where(s => s.Status != QuardScheduleItemStatus.Paid).OrderBy(s => s.InstallmentNumber))
        {
            item.ApplyPayment(ref availableFeePayment, ref availablePrincipalPayment, paymentDate);
            if (availableFeePayment.Amount == 0 && availablePrincipalPayment.Amount == 0)
                break;
        }

        var totalFeeApplied = initialFee - availableFeePayment;
        var totalPrincipalApplied = initialPrincipal - availablePrincipalPayment;

        // If there was excess principal payment beyond schedule
        if (availablePrincipalPayment.Amount > 0)
        {
            totalPrincipalApplied += availablePrincipalPayment;
        }

        PaidAdministrativeFee += totalFeeApplied;
        PaidTaWidhCharity += availableTaWidhPayment;

        var principalToReduce = OutstandingPrincipal < totalPrincipalApplied ? OutstandingPrincipal : totalPrincipalApplied;
        OutstandingPrincipal -= principalToReduce;

        if (OutstandingPrincipal.Amount == 0m)
        {
            Status = QuardFacilityStatus.PaidOff;
        }

        return (totalFeeApplied, availableTaWidhPayment, principalToReduce);
    }

    public QuardPartSettlementRecord ProcessPartSettlement(
        Money settlementAmount,
        QuardPartSettlementOption option,
        DateOnly settlementDate,
        string processedByUserId)
    {
        ArgumentNullException.ThrowIfNull(settlementAmount);
        if (settlementAmount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidPartSettlementAmountInvariant",
                "BRPD 4.3.8",
                "Part settlement amount must be strictly positive.");
        }

        if (settlementAmount > OutstandingPrincipal)
        {
            throw new InvariantViolationException(
                "PartSettlementExceedsPrincipalInvariant",
                "BRPD 4.3.8",
                $"Part settlement amount ({settlementAmount.Amount:N2}) cannot exceed outstanding principal ({OutstandingPrincipal.Amount:N2}).");
        }

        var prePrincipal = OutstandingPrincipal;
        var preTenor = RemainingTenorMonths;
        var preInstallment = MonthlyInstallmentAmount;

        OutstandingPrincipal -= settlementAmount;

        int postTenor;
        Money postInstallment;

        if (OutstandingPrincipal.Amount == 0m)
        {
            postTenor = 0;
            postInstallment = Money.Zero(SanctionLimit.Currency);
            RemainingTenorMonths = 0;
            MonthlyInstallmentAmount = Money.Zero(SanctionLimit.Currency);
            Status = QuardFacilityStatus.PaidOff;
            _scheduleItems.Clear();
        }
        else if (option == QuardPartSettlementOption.ReduceTenorKeepInstallment)
        {
            // Option A: Reduce tenor, keep installment constant
            postInstallment = preInstallment;
            var calculatedMonths = (int)Math.Ceiling(OutstandingPrincipal.Amount / Math.Max(1m, preInstallment.Amount));
            postTenor = Math.Max(1, calculatedMonths);
            RemainingTenorMonths = postTenor;
            RegenerateRepaymentSchedule(settlementDate);
        }
        else
        {
            // Option B: Reduce installment, keep tenor constant
            postTenor = preTenor;
            var calculatedInstallment = Math.Round(OutstandingPrincipal.Amount / Math.Max(1, preTenor), 2);
            postInstallment = new Money(calculatedInstallment, SanctionLimit.Currency);
            MonthlyInstallmentAmount = postInstallment;
            RegenerateRepaymentSchedule(settlementDate);
        }

        var record = new QuardPartSettlementRecord(
            Guid.NewGuid(),
            Id,
            settlementAmount,
            option,
            settlementDate,
            prePrincipal,
            OutstandingPrincipal,
            preTenor,
            postTenor,
            preInstallment,
            postInstallment,
            processedByUserId);

        _partSettlementRecords.Add(record);
        return record;
    }

    public (Money PrincipalPayoff, Money UnpaidFee, Money UnpaidTaWidh, Money PrepaymentPenalty) EarlyRedemptionPayoff(
        DateOnly payoffDate,
        string processedByUserId)
    {
        if (Status == QuardFacilityStatus.Closed || Status == QuardFacilityStatus.PaidOff)
        {
            throw new InvariantViolationException(
                "FacilityAlreadySettledInvariant",
                "BRPD 4.3.7",
                $"Quard facility is already {Status}.");
        }

        // ARCHITECTURAL INTENT: Strictly 0.00% prepayment penalty under Shariah rules (BRPD 4.3.7)
        var prepaymentPenalty = Money.Zero(SanctionLimit.Currency);
        var principalPayoff = OutstandingPrincipal;
        var unpaidFee = ActualAdministrativeFee - PaidAdministrativeFee;
        var unpaidTaWidh = AccruedTaWidhCharity - PaidTaWidhCharity;

        PaidAdministrativeFee += unpaidFee;
        PaidTaWidhCharity += unpaidTaWidh;
        OutstandingPrincipal = Money.Zero(SanctionLimit.Currency);

        foreach (var item in _scheduleItems.Where(s => s.Status != QuardScheduleItemStatus.Paid))
        {
            var availFee = item.FeeDue - item.FeePaid;
            var availPrinc = item.PrincipalDue - item.PrincipalPaid;
            item.ApplyPayment(ref availFee, ref availPrinc, payoffDate);
        }

        Status = QuardFacilityStatus.Closed;
        ClosedAtUtc = DateTime.UtcNow;

        return (principalPayoff, unpaidFee, unpaidTaWidh, prepaymentPenalty);
    }

    public void EvaluateArrearsAndProvisioning(DateOnly evaluationDate)
    {
        if (Status == QuardFacilityStatus.Closed || Status == QuardFacilityStatus.PaidOff)
            return;

        int maxDpd = 0;
        foreach (var item in _scheduleItems.Where(s => s.Status != QuardScheduleItemStatus.Paid && s.DueDate < evaluationDate))
        {
            item.MarkOverdue();
            int dpd = evaluationDate.DayNumber - item.DueDate.DayNumber;
            if (dpd > maxDpd)
            {
                maxDpd = dpd;
            }
        }

        DaysPastDue = maxDpd;

        // Bangladesh Bank Loan Classification Buckets (BRPD 4.3.6)
        decimal provisionRate;
        if (DaysPastDue < 60)
        {
            ClassificationStatus = DaysPastDue < 30 ? LoanClassificationGrade.Standard : LoanClassificationGrade.SpecialMentionAccount_SMA;
            provisionRate = DaysPastDue < 30 ? 0.01m : 0.05m;
            Status = DaysPastDue < 30 ? QuardFacilityStatus.Active : QuardFacilityStatus.InArrears;
        }
        else if (DaysPastDue < 180)
        {
            ClassificationStatus = LoanClassificationGrade.SubStandard_SS;
            provisionRate = 0.20m;
            Status = QuardFacilityStatus.Impaired;
        }
        else if (DaysPastDue < 360)
        {
            ClassificationStatus = LoanClassificationGrade.Doubtful_DF;
            provisionRate = 0.50m;
            Status = QuardFacilityStatus.Impaired;
        }
        else
        {
            ClassificationStatus = LoanClassificationGrade.BadLoss_BL;
            provisionRate = 1.00m;
            Status = QuardFacilityStatus.Impaired;
        }

        RequiredProvisionAmount = new Money(
            Math.Round(OutstandingPrincipal.Amount * provisionRate, 2),
            SanctionLimit.Currency);

        // Calculate Ta'widh late payment compensation (BRPD 4.3.9) strictly to Charity Suspense
        if (DaysPastDue > 0)
        {
            // Standard late fee compensation formula (e.g. 2% p.a. equivalent daily compensation on overdue principal)
            var dailyRate = 0.02m / 365m;
            var taWidhIncrement = Math.Round(OutstandingPrincipal.Amount * dailyRate * DaysPastDue, 2);
            AccruedTaWidhCharity = new Money(taWidhIncrement, SanctionLimit.Currency);
        }
    }

    public void AmendFinancialData(decimal newInterestRate, decimal newProfitRate)
    {
        // ARCHITECTURAL INTENT: Strict 0.00% interest/profit lock (BRPD 4.3.4-i)
        if (newInterestRate != 0.00m || newProfitRate != 0.00m)
        {
            throw new InvariantViolationException(
                "QuardNonZeroInterestForbiddenInvariant",
                "BRPD 4.3.4-i",
                $"Quard contracts strictly forbid charging interest or profit. Attempted interest: {newInterestRate}%, profit: {newProfitRate}%.");
        }

        InterestRate = 0.00m;
        ProfitRate = 0.00m;
    }

    public void AmendStaticData(string? purposeCode, string? misSectorCode)
    {
        if (!string.IsNullOrWhiteSpace(purposeCode))
            PurposeCode = purposeCode.Trim();
        if (!string.IsNullOrWhiteSpace(misSectorCode))
            MisSectorCode = misSectorCode.Trim();
    }
}
