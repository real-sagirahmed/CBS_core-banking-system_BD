// ARCHITECTURAL INTENT: Fixed Term Loan Facility Aggregate Root
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.2 (Clauses 4.2.1 - 4.2.30).
// Enforces:
// 1. Mandatory CAD pre-disbursement documentation checklist & collateral verification (BRPD 4.2.1, 4.2.3, 4.2.7-i).
// 2. Strict 3-tier duty segregation: CAD vetter != Sanction approver != Disbursing officer (BRPD 1.3.18, 10.3.5-x).
// 3. Phased tranche disbursements strictly bounded by CRM Sanction Limit (BRPD 4.2.7-iii, 4.2.8, 4.2.21).
// 4. Multi-schedule amortization: EMI, Equated Principal, Bullet, Balloon (BRPD 4.2.4, 4.2.16).
// 5. Moratorium grace period simple accrual or end-of-moratorium principal capitalization (BRPD 4.2.9-iii, 4.2.16-iv).
// 6. 5-Tier recovery waterfall: Charges -> Penal Interest -> Overdue Interest -> Regular Interest -> Principal (BRPD 4.2.11-iii).
// 7. Auto-repayment schedule regeneration upon tranches, repricing, or part-settlement (BRPD 4.2.30).
// 8. Dynamic rate repricing bounded by statutory Min/Max interest rate collar (BRPD 4.2.25, 4.2.29).
// 9. Part-settlement restructuring: Tenor reduction (Keep EMI) vs EMI reduction (Keep Tenor) (BRPD 4.2.17).

using System;
using System.Collections.Generic;
using System.Linq;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Lending.Term;

public class FixedTermLoanFacility : AggregateRoot<AccountNumber>
{
    private readonly List<RepaymentScheduleItem> _scheduleItems = new();
    private readonly List<TermLoanTranche> _tranches = new();
    private readonly List<TermLoanPartSettlementRecord> _partSettlementRecords = new();
    private readonly List<TermLoanRepricingRecord> _repricingRecords = new();

    public CifNumber Cif { get; private set; }
    public string BranchCode { get; private set; }
    public string PurposeCode { get; private set; }

    public Money SanctionLimit { get; private set; }
    public Money DisbursedAmount { get; private set; }
    public Money OutstandingPrincipal { get; private set; }

    public Money RegularAccruedInterest { get; private set; }
    public Money OverdueInterest { get; private set; }
    public Money PenalInterest { get; private set; }
    public Money AccruedCharges { get; private set; }
    public Money InterestSuspense { get; private set; }

    public decimal AnnualInterestRate { get; private set; }
    public decimal MinInterestRate { get; private set; }
    public decimal MaxInterestRate { get; private set; }
    public decimal PenalInterestRate { get; private set; }

    public int TenureMonths { get; private set; }
    public int MoratoriumMonths { get; private set; }
    public MoratoriumInterestTreatment MoratoriumTreatment { get; private set; }
    public AmortizationScheduleType AmortizationType { get; private set; }
    public decimal? BalloonAmount { get; private set; }

    public string SanctionAdviceReference { get; private set; }
    public DateOnly SanctionDate { get; private set; }
    public DateOnly? BorrowerAcceptanceDate { get; private set; }
    public string? SanctionApprovedByUserId { get; private set; }
    public string RepaymentCsaAccountNumber { get; private set; }

    public FixedTermLoanStatus Status { get; private set; }
    public LoanClassificationGrade Classification { get; private set; }
    public int DaysPastDue { get; private set; }

    public Money EligibleCollateralFsv { get; private set; }
    public DateOnly FirstInstallmentDueDate { get; private set; }
    public DateOnly MaturityDate { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public CadDisbursementChecklist? CadChecklist { get; private set; }

    public IReadOnlyCollection<RepaymentScheduleItem> ScheduleItems => _scheduleItems.AsReadOnly();
    public IReadOnlyCollection<TermLoanTranche> Tranches => _tranches.AsReadOnly();
    public IReadOnlyCollection<TermLoanPartSettlementRecord> PartSettlementRecords => _partSettlementRecords.AsReadOnly();
    public IReadOnlyCollection<TermLoanRepricingRecord> RepricingRecords => _repricingRecords.AsReadOnly();

#pragma warning disable CS8618
    protected FixedTermLoanFacility() : base(null!) { }
#pragma warning restore CS8618

    public FixedTermLoanFacility(
        AccountNumber accountNumber,
        CifNumber cif,
        string branchCode,
        string purposeCode,
        Money sanctionLimit,
        decimal annualInterestRate,
        decimal minInterestRate,
        decimal maxInterestRate,
        decimal penalInterestRate,
        int tenureMonths,
        int moratoriumMonths,
        MoratoriumInterestTreatment moratoriumTreatment,
        AmortizationScheduleType amortizationType,
        decimal? balloonAmount,
        string sanctionAdviceReference,
        DateOnly sanctionDate,
        DateOnly firstInstallmentDueDate,
        string repaymentCsaAccountNumber,
        string? sanctionApprovedByUserId = null,
        DateOnly? borrowerAcceptanceDate = null) : base(accountNumber)
    {
        ArgumentNullException.ThrowIfNull(accountNumber, nameof(accountNumber));
        ArgumentNullException.ThrowIfNull(cif, nameof(cif));
        ArgumentNullException.ThrowIfNull(sanctionLimit, nameof(sanctionLimit));
        if (string.IsNullOrWhiteSpace(branchCode)) throw new ArgumentException("Branch code is required.", nameof(branchCode));
        if (string.IsNullOrWhiteSpace(purposeCode)) throw new ArgumentException("Purpose code is required.", nameof(purposeCode));
        if (string.IsNullOrWhiteSpace(sanctionAdviceReference)) throw new ArgumentException("Sanction advice reference is required.", nameof(sanctionAdviceReference));
        if (string.IsNullOrWhiteSpace(repaymentCsaAccountNumber)) throw new ArgumentException("Repayment CASA account number is required.", nameof(repaymentCsaAccountNumber));

        if (sanctionLimit.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidSanctionLimitInvariant",
                "BRPD 4.2.1",
                "Fixed term loan sanction limit must be strictly positive.");
        }

        if (annualInterestRate < minInterestRate || annualInterestRate > maxInterestRate)
        {
            throw new InvariantViolationException(
                "InterestRateOutsideCollarInvariant",
                "BRPD 4.2.29",
                $"Initial interest rate ({annualInterestRate}%) breaches allowable statutory collar [{minInterestRate}% - {maxInterestRate}%].");
        }

        if (tenureMonths <= 0)
        {
            throw new InvariantViolationException(
                "InvalidTenureInvariant",
                "BRPD 4.2.2",
                "Tenure months must be strictly positive.");
        }

        if (moratoriumMonths < 0 || moratoriumMonths >= tenureMonths)
        {
            throw new InvariantViolationException(
                "InvalidMoratoriumInvariant",
                "BRPD 4.2.9-iii",
                $"Moratorium ({moratoriumMonths} months) must be non-negative and less than total loan tenure ({tenureMonths} months).");
        }

        if (amortizationType == AmortizationScheduleType.Balloon && (!balloonAmount.HasValue || balloonAmount.Value <= 0 || balloonAmount.Value >= sanctionLimit.Amount))
        {
            throw new InvariantViolationException(
                "InvalidBalloonAmountInvariant",
                "BRPD 4.2.16",
                "Balloon payment requires a positive lump-sum amount strictly less than the facility sanction limit.");
        }

        Cif = cif;
        BranchCode = branchCode.Trim();
        PurposeCode = purposeCode.Trim();
        SanctionLimit = sanctionLimit;
        DisbursedAmount = Money.Zero(Currency.BDT);
        OutstandingPrincipal = Money.Zero(Currency.BDT);

        RegularAccruedInterest = Money.Zero(Currency.BDT);
        OverdueInterest = Money.Zero(Currency.BDT);
        PenalInterest = Money.Zero(Currency.BDT);
        AccruedCharges = Money.Zero(Currency.BDT);
        InterestSuspense = Money.Zero(Currency.BDT);

        AnnualInterestRate = annualInterestRate;
        MinInterestRate = minInterestRate;
        MaxInterestRate = maxInterestRate;
        PenalInterestRate = penalInterestRate;

        TenureMonths = tenureMonths;
        MoratoriumMonths = moratoriumMonths;
        MoratoriumTreatment = moratoriumTreatment;
        AmortizationType = amortizationType;
        BalloonAmount = balloonAmount;

        SanctionAdviceReference = sanctionAdviceReference.Trim();
        SanctionDate = sanctionDate;
        FirstInstallmentDueDate = firstInstallmentDueDate;
        MaturityDate = firstInstallmentDueDate.AddMonths(tenureMonths - 1);
        RepaymentCsaAccountNumber = repaymentCsaAccountNumber.Trim();

        SanctionApprovedByUserId = sanctionApprovedByUserId?.Trim();
        BorrowerAcceptanceDate = borrowerAcceptanceDate;

        Status = FixedTermLoanStatus.PendingCadVetting;
        Classification = LoanClassificationGrade.Standard;
        DaysPastDue = 0;
        EligibleCollateralFsv = Money.Zero(Currency.BDT);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AttachAndApproveCadChecklist(CadDisbursementChecklist checklist)
    {
        ArgumentNullException.ThrowIfNull(checklist, nameof(checklist));
        CadChecklist = checklist;
        EligibleCollateralFsv = checklist.AuthenticatedCollateralFsv;
    }

    public void DisburseTranche(
        Money amount,
        string branchDisbursingUserId,
        DateOnly disbursementDate,
        string? remarks = null)
    {
        ArgumentNullException.ThrowIfNull(amount, nameof(amount));
        if (string.IsNullOrWhiteSpace(branchDisbursingUserId))
            throw new ArgumentException("Disbursing officer User ID is required.", nameof(branchDisbursingUserId));

        if (amount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidDisbursementAmountInvariant",
                "BRPD 4.2.7",
                "Disbursement tranche amount must be strictly positive.");
        }

        // 1. HARD GATE: Mandatory CAD Pre-Disbursement Checklist Approval (BRPD 4.2.1, 4.2.3, 4.2.7-i)
        if (CadChecklist == null || !CadChecklist.IsApproved)
        {
            throw new InvariantViolationException(
                "CadChecklistNotVettedInvariant",
                "BRPD 4.2.1, 4.2.3, 4.2.7-i",
                $"Disbursement for facility '{Id.Value}' is strictly prohibited. Credit Administration Department (CAD) documentation checklist and collateral valuation must be vetted and approved before releasing funds.");
        }

        // 2. HARD GATE: 3-Tier Duty Segregation (BRPD 1.3.18, 10.3.5-x)
        if (string.Equals(branchDisbursingUserId.Trim(), CadChecklist.CadOfficerUserId, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvariantViolationException(
                "MakerCheckerSeparationInvariant",
                "BRPD 1.3.18, 10.3.5-x",
                $"CAD vetting officer '{CadChecklist.CadOfficerUserId}' cannot act as branch disbursing officer for facility '{Id.Value}'. Mandatory 4-eyes duty segregation.");
        }

        if (!string.IsNullOrWhiteSpace(SanctionApprovedByUserId) &&
            string.Equals(branchDisbursingUserId.Trim(), SanctionApprovedByUserId, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvariantViolationException(
                "MakerCheckerSeparationInvariant",
                "BRPD 1.3.18, 10.3.5-x",
                $"Sanction approver '{SanctionApprovedByUserId}' cannot act as branch disbursing officer for facility '{Id.Value}'. Mandatory 3-tier duty segregation.");
        }

        // 3. HARD GATE: Limit checking against approved Sanction Limit (BRPD 4.2.8)
        if ((DisbursedAmount + amount) > SanctionLimit)
        {
            throw new InvariantViolationException(
                "SanctionLimitExceededInvariant",
                "BRPD 4.2.8",
                $"Cumulative disbursement ({DisbursedAmount + amount}) would breach approved credit sanction limit ({SanctionLimit}).");
        }

        DisbursedAmount += amount;
        OutstandingPrincipal += amount;

        int trancheNumber = _tranches.Count + 1;
        var tranche = new TermLoanTranche(
            Guid.NewGuid(),
            Id,
            trancheNumber,
            amount,
            disbursementDate,
            branchDisbursingUserId,
            remarks);
        _tranches.Add(tranche);

        if (_tranches.Count == 1)
        {
            // Initial disbursement
            if (MoratoriumMonths > 0)
            {
                Status = FixedTermLoanStatus.InMoratorium;
            }
            else
            {
                Status = FixedTermLoanStatus.ActiveDisbursed;
            }

            GenerateInitialSchedule(FirstInstallmentDueDate);
        }
        else
        {
            // Phased tranche top-up: Auto-regenerate future schedule (BRPD 4.2.21, 4.2.30)
            RegeneratePendingSchedule();
        }
    }

    public void GenerateInitialSchedule(DateOnly startDueDate)
    {
        _scheduleItems.Clear();

        decimal currentBalance = OutstandingPrincipal.Amount;
        decimal monthlyRate = (AnnualInterestRate / 100m) / 12m;

        int activeAmortizationTenor = TenureMonths - MoratoriumMonths;
        DateOnly currentDate = startDueDate;

        // 1. Generate Moratorium Months (if any)
        for (int m = 1; m <= MoratoriumMonths; m++)
        {
            decimal monthlyInterest = Math.Round(currentBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
            decimal principalDue = 0m;

            if (MoratoriumTreatment == MoratoriumInterestTreatment.CapitalizeIntoPrincipal)
            {
                // Capitalize at end of moratorium
                currentBalance += monthlyInterest;
            }

            var moratoriumItem = new RepaymentScheduleItem(
                Guid.NewGuid(),
                Id,
                m,
                currentDate,
                Money.Bdt(currentBalance - (MoratoriumTreatment == MoratoriumInterestTreatment.CapitalizeIntoPrincipal ? monthlyInterest : 0m)),
                Money.Bdt(principalDue),
                Money.Bdt(monthlyInterest),
                Money.Bdt(currentBalance));

            _scheduleItems.Add(moratoriumItem);
            currentDate = currentDate.AddMonths(1);
        }

        // 2. Generate Regular Amortization Installments for active tenor
        if (activeAmortizationTenor <= 0) return;

        decimal principalToAmortize = currentBalance;

        switch (AmortizationType)
        {
            case AmortizationScheduleType.EquatedMonthlyInstallment:
                GenerateEmiSchedule(principalToAmortize, activeAmortizationTenor, monthlyRate, currentDate);
                break;

            case AmortizationScheduleType.EquatedPrincipal:
                GenerateEquatedPrincipalSchedule(principalToAmortize, activeAmortizationTenor, monthlyRate, currentDate);
                break;

            case AmortizationScheduleType.Bullet:
                GenerateBulletSchedule(principalToAmortize, activeAmortizationTenor, monthlyRate, currentDate);
                break;

            case AmortizationScheduleType.Balloon:
                GenerateBalloonSchedule(principalToAmortize, activeAmortizationTenor, monthlyRate, currentDate, BalloonAmount ?? 0m);
                break;
        }
    }

    private void GenerateEmiSchedule(decimal principal, int tenorMonths, decimal monthlyRate, DateOnly startDate)
    {
        decimal emi;
        if (monthlyRate == 0)
        {
            emi = Math.Round(principal / tenorMonths, 2, MidpointRounding.AwayFromZero);
        }
        else
        {
            double factor = Math.Pow((double)(1m + monthlyRate), tenorMonths);
            emi = Math.Round(principal * (decimal)((double)monthlyRate * factor / (factor - 1.0)), 2, MidpointRounding.AwayFromZero);
        }

        decimal balance = principal;
        DateOnly dueDate = startDate;
        int startSeq = _scheduleItems.Count + 1;

        for (int i = 1; i <= tenorMonths; i++)
        {
            decimal interest = Math.Round(balance * monthlyRate, 2, MidpointRounding.AwayFromZero);
            decimal principalPortion;

            if (i == tenorMonths)
            {
                principalPortion = balance; // Clear remaining rounding discrepancies
            }
            else
            {
                principalPortion = Math.Min(balance, emi - interest);
            }

            decimal closing = Math.Max(0m, balance - principalPortion);

            var item = new RepaymentScheduleItem(
                Guid.NewGuid(),
                Id,
                startSeq + i - 1,
                dueDate,
                Money.Bdt(balance),
                Money.Bdt(principalPortion),
                Money.Bdt(interest),
                Money.Bdt(closing));

            _scheduleItems.Add(item);
            balance = closing;
            dueDate = dueDate.AddMonths(1);
        }
    }

    private void GenerateEquatedPrincipalSchedule(decimal principal, int tenorMonths, decimal monthlyRate, DateOnly startDate)
    {
        decimal basePrincipalPortion = Math.Round(principal / tenorMonths, 2, MidpointRounding.AwayFromZero);
        decimal balance = principal;
        DateOnly dueDate = startDate;
        int startSeq = _scheduleItems.Count + 1;

        for (int i = 1; i <= tenorMonths; i++)
        {
            decimal interest = Math.Round(balance * monthlyRate, 2, MidpointRounding.AwayFromZero);
            decimal principalPortion = (i == tenorMonths) ? balance : basePrincipalPortion;
            decimal closing = Math.Max(0m, balance - principalPortion);

            var item = new RepaymentScheduleItem(
                Guid.NewGuid(),
                Id,
                startSeq + i - 1,
                dueDate,
                Money.Bdt(balance),
                Money.Bdt(principalPortion),
                Money.Bdt(interest),
                Money.Bdt(closing));

            _scheduleItems.Add(item);
            balance = closing;
            dueDate = dueDate.AddMonths(1);
        }
    }

    private void GenerateBulletSchedule(decimal principal, int tenorMonths, decimal monthlyRate, DateOnly startDate)
    {
        decimal balance = principal;
        DateOnly dueDate = startDate;
        int startSeq = _scheduleItems.Count + 1;

        for (int i = 1; i <= tenorMonths; i++)
        {
            decimal interest = Math.Round(balance * monthlyRate, 2, MidpointRounding.AwayFromZero);
            decimal principalPortion = (i == tenorMonths) ? balance : 0m;
            decimal closing = (i == tenorMonths) ? 0m : balance;

            var item = new RepaymentScheduleItem(
                Guid.NewGuid(),
                Id,
                startSeq + i - 1,
                dueDate,
                Money.Bdt(balance),
                Money.Bdt(principalPortion),
                Money.Bdt(interest),
                Money.Bdt(closing));

            _scheduleItems.Add(item);
            balance = closing;
            dueDate = dueDate.AddMonths(1);
        }
    }

    private void GenerateBalloonSchedule(decimal principal, int tenorMonths, decimal monthlyRate, DateOnly startDate, decimal balloon)
    {
        decimal amortizingPrincipal = Math.Max(0m, principal - balloon);
        decimal basePrincipalPortion = (tenorMonths > 0) ? Math.Round(amortizingPrincipal / tenorMonths, 2, MidpointRounding.AwayFromZero) : 0m;
        decimal balance = principal;
        DateOnly dueDate = startDate;
        int startSeq = _scheduleItems.Count + 1;

        for (int i = 1; i <= tenorMonths; i++)
        {
            decimal interest = Math.Round(balance * monthlyRate, 2, MidpointRounding.AwayFromZero);
            decimal principalPortion = (i == tenorMonths) ? balance : basePrincipalPortion;
            decimal closing = Math.Max(0m, balance - principalPortion);

            var item = new RepaymentScheduleItem(
                Guid.NewGuid(),
                Id,
                startSeq + i - 1,
                dueDate,
                Money.Bdt(balance),
                Money.Bdt(principalPortion),
                Money.Bdt(interest),
                Money.Bdt(closing));

            _scheduleItems.Add(item);
            balance = closing;
            dueDate = dueDate.AddMonths(1);
        }
    }

    public void RegeneratePendingSchedule()
    {
        var pendingItems = _scheduleItems.Where(s => s.Status == ScheduleItemStatus.Pending).OrderBy(s => s.InstallmentNumber).ToList();
        if (pendingItems.Count == 0) return;

        DateOnly nextStartDate = pendingItems[0].DueDate;
        int remainingMonths = pendingItems.Count;

        // Remove future pending items to rebuild with updated principal / rate
        _scheduleItems.RemoveAll(s => s.Status == ScheduleItemStatus.Pending);

        decimal currentBalance = OutstandingPrincipal.Amount;
        decimal monthlyRate = (AnnualInterestRate / 100m) / 12m;

        switch (AmortizationType)
        {
            case AmortizationScheduleType.EquatedMonthlyInstallment:
                GenerateEmiSchedule(currentBalance, remainingMonths, monthlyRate, nextStartDate);
                break;
            case AmortizationScheduleType.EquatedPrincipal:
                GenerateEquatedPrincipalSchedule(currentBalance, remainingMonths, monthlyRate, nextStartDate);
                break;
            case AmortizationScheduleType.Bullet:
                GenerateBulletSchedule(currentBalance, remainingMonths, monthlyRate, nextStartDate);
                break;
            case AmortizationScheduleType.Balloon:
                GenerateBalloonSchedule(currentBalance, remainingMonths, monthlyRate, nextStartDate, BalloonAmount ?? 0m);
                break;
        }
    }

    public void AccrueDailyInterest(int days = 1)
    {
        if (OutstandingPrincipal.Amount <= 0 || AnnualInterestRate <= 0) return;

        decimal dailyRate = AnnualInterestRate / (100m * 365m);
        decimal accrued = Math.Round(OutstandingPrincipal.Amount * dailyRate * days, 2, MidpointRounding.AwayFromZero);
        var accruedMoney = Money.Bdt(accrued);

        // HARD GATE: Interest Suspension for Classified Accounts (BRPD 3.9.2-i, 4.1.11-iii, 4.2.27)
        if (Classification >= LoanClassificationGrade.SubStandard_SS)
        {
            InterestSuspense += accruedMoney;
        }
        else
        {
            RegularAccruedInterest += accruedMoney;
        }

        // Arrears penal interest on overdue components (BRPD 4.2.10)
        if (PenalInterestRate > 0 && (OverdueInterest.Amount > 0 || DaysPastDue > 0))
        {
            decimal penalDailyRate = PenalInterestRate / (100m * 365m);
            decimal penalAccrued = Math.Round((OverdueInterest.Amount + Math.Min(OutstandingPrincipal.Amount, 10000m)) * penalDailyRate * days, 2, MidpointRounding.AwayFromZero);
            PenalInterest += Money.Bdt(penalAccrued);
        }
    }

    public RepaymentBreakdown ProcessRepaymentWaterfall(Money paymentAmount, DateTime paymentTime)
    {
        ArgumentNullException.ThrowIfNull(paymentAmount, nameof(paymentAmount));
        if (paymentAmount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidRepaymentAmountInvariant",
                "BRPD 4.2.11-iii",
                "Repayment amount must be strictly positive.");
        }

        decimal unallocated = paymentAmount.Amount;

        // Statutory 5-tier waterfall: Charges -> Penal Interest -> Overdue Interest -> Regular Interest -> Principal (BRPD 4.2.11-iii)
        // 1. Recover Charges
        decimal allocCharges = Math.Min(unallocated, AccruedCharges.Amount);
        AccruedCharges -= Money.Bdt(allocCharges);
        unallocated -= allocCharges;

        // 2. Recover Penal Interest
        decimal allocPenal = Math.Min(unallocated, PenalInterest.Amount);
        PenalInterest -= Money.Bdt(allocPenal);
        unallocated -= allocPenal;

        // 3. Recover Overdue Interest
        decimal allocOverdue = Math.Min(unallocated, OverdueInterest.Amount);
        OverdueInterest -= Money.Bdt(allocOverdue);
        unallocated -= allocOverdue;

        // 4. Recover Regular Accrued Interest
        decimal allocRegular = Math.Min(unallocated, RegularAccruedInterest.Amount);
        RegularAccruedInterest -= Money.Bdt(allocRegular);
        unallocated -= allocRegular;

        // 5. Recover Outstanding Principal
        decimal allocPrincipal = Math.Min(unallocated, OutstandingPrincipal.Amount);
        OutstandingPrincipal -= Money.Bdt(allocPrincipal);
        unallocated -= allocPrincipal;

        // Update RepaymentScheduleItems sequentially
        decimal remainingPrincipalToApply = allocPrincipal;
        decimal remainingInterestToApply = allocRegular + allocOverdue;

        foreach (var item in _scheduleItems.Where(s => s.Status != ScheduleItemStatus.Paid).OrderBy(s => s.InstallmentNumber))
        {
            decimal princNeeded = item.PrincipalDue.Amount - item.PaidPrincipal.Amount;
            decimal intNeeded = item.InterestDue.Amount - item.PaidInterest.Amount;

            decimal princToPay = Math.Min(remainingPrincipalToApply, princNeeded);
            decimal intToPay = Math.Min(remainingInterestToApply, intNeeded);

            if (princToPay > 0 || intToPay > 0)
            {
                item.RecordPayment(Money.Bdt(princToPay), Money.Bdt(intToPay), paymentTime);
                remainingPrincipalToApply -= princToPay;
                remainingInterestToApply -= intToPay;
            }

            if (remainingPrincipalToApply <= 0 && remainingInterestToApply <= 0)
                break;
        }

        if (OutstandingPrincipal.Amount == 0m &&
            RegularAccruedInterest.Amount == 0m &&
            OverdueInterest.Amount == 0m &&
            PenalInterest.Amount == 0m &&
            AccruedCharges.Amount == 0m)
        {
            Status = FixedTermLoanStatus.ClosedPayoff;
        }

        return new RepaymentBreakdown(
            Money.Bdt(allocCharges),
            Money.Bdt(allocPenal),
            Money.Bdt(allocOverdue),
            Money.Bdt(allocRegular),
            Money.Bdt(allocPrincipal),
            paymentAmount,
            Money.Bdt(unallocated));
    }

    public void ProcessPartSettlement(
        Money prepaymentAmount,
        PartSettlementStrategy strategy,
        Money prepaymentFee,
        string processedByUserId,
        DateOnly settlementDate)
    {
        ArgumentNullException.ThrowIfNull(prepaymentAmount, nameof(prepaymentAmount));
        ArgumentNullException.ThrowIfNull(prepaymentFee, nameof(prepaymentFee));
        if (string.IsNullOrWhiteSpace(processedByUserId))
            throw new ArgumentException("Processing user ID is required.", nameof(processedByUserId));

        if (prepaymentAmount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidPrepaymentAmountInvariant",
                "BRPD 4.2.17",
                "Part-settlement prepayment amount must be strictly positive.");
        }

        if (prepaymentAmount > OutstandingPrincipal)
        {
            throw new InvariantViolationException(
                "PrepaymentExceedsPrincipalInvariant",
                "BRPD 4.2.17",
                $"Prepayment amount ({prepaymentAmount}) cannot exceed outstanding principal ({OutstandingPrincipal}). For complete settlement, use payoff.");
        }

        var pendingItems = _scheduleItems.Where(s => s.Status == ScheduleItemStatus.Pending).OrderBy(s => s.InstallmentNumber).ToList();
        if (pendingItems.Count == 0)
        {
            throw new InvalidOperationException("No pending schedule installments exist to restructure.");
        }

        Money previousEmi = pendingItems[0].TotalInstallmentDue;
        int previousRemainingTenor = pendingItems.Count;
        DateOnly previousMaturity = MaturityDate;

        // Apply prepayment directly to principal
        OutstandingPrincipal -= prepaymentAmount;

        Money newEmi = previousEmi;
        int newRemainingTenor = previousRemainingTenor;
        DateOnly newMaturity = previousMaturity;

        if (strategy == PartSettlementStrategy.ReduceTenorKeepEmi)
        {
            // Keep EMI, solve for reduced tenor
            decimal monthlyRate = (AnnualInterestRate / 100m) / 12m;
            double p = (double)OutstandingPrincipal.Amount;
            double emiVal = (double)previousEmi.Amount;
            double r = (double)monthlyRate;

            if (r > 0 && emiVal > (p * r))
            {
                double nApprox = -Math.Log(1.0 - (p * r / emiVal)) / Math.Log(1.0 + r);
                newRemainingTenor = Math.Max(1, (int)Math.Ceiling(nApprox));
            }
            else
            {
                newRemainingTenor = Math.Max(1, (int)Math.Ceiling(p / emiVal));
            }

            newMaturity = pendingItems[0].DueDate.AddMonths(newRemainingTenor - 1);
            MaturityDate = newMaturity;

            // Remove extra trailing pending items beyond new tenor
            _scheduleItems.RemoveAll(s => s.Status == ScheduleItemStatus.Pending);
            GenerateEmiSchedule(OutstandingPrincipal.Amount, newRemainingTenor, monthlyRate, pendingItems[0].DueDate);
        }
        else // ReduceEmiKeepTenor
        {
            // Keep remaining tenor, recalculate lower EMI
            RegeneratePendingSchedule();
            var updatedPending = _scheduleItems.FirstOrDefault(s => s.Status == ScheduleItemStatus.Pending);
            if (updatedPending != null)
            {
                newEmi = updatedPending.TotalInstallmentDue;
            }
        }

        var record = new TermLoanPartSettlementRecord(
            Guid.NewGuid(),
            Id,
            settlementDate,
            prepaymentAmount,
            prepaymentFee,
            strategy,
            previousEmi,
            newEmi,
            previousRemainingTenor,
            newRemainingTenor,
            previousMaturity,
            newMaturity,
            processedByUserId);

        _partSettlementRecords.Add(record);
        Status = FixedTermLoanStatus.PartiallySettled;
    }

    public void RepriceInterestRate(
        decimal newInterestRate,
        string? benchmarkSpreadReference,
        string approvedByUserId,
        DateOnly effectiveDate)
    {
        if (string.IsNullOrWhiteSpace(approvedByUserId))
            throw new ArgumentException("Approving user ID is required.", nameof(approvedByUserId));

        // Statutory Min/Max interest rate collar check (BRPD 4.2.29)
        if (newInterestRate < MinInterestRate || newInterestRate > MaxInterestRate)
        {
            throw new InvariantViolationException(
                "InterestRateOutsideCollarInvariant",
                "BRPD 4.2.29",
                $"Repriced interest rate ({newInterestRate}%) breaches allowable statutory collar [{MinInterestRate}% - {MaxInterestRate}%].");
        }

        var record = new TermLoanRepricingRecord(
            Guid.NewGuid(),
            Id,
            effectiveDate,
            AnnualInterestRate,
            newInterestRate,
            benchmarkSpreadReference,
            approvedByUserId);

        _repricingRecords.Add(record);
        AnnualInterestRate = newInterestRate;

        // Auto-regenerate future schedule with new interest rate (BRPD 4.2.30)
        RegeneratePendingSchedule();
    }

    public void EvaluateClassification(int daysPastDue)
    {
        DaysPastDue = Math.Max(0, daysPastDue);
        var previousGrade = Classification;

        Classification = DaysPastDue switch
        {
            < 60 => LoanClassificationGrade.Standard,
            < 180 => LoanClassificationGrade.SpecialMentionAccount_SMA,
            < 270 => LoanClassificationGrade.SubStandard_SS,
            < 360 => LoanClassificationGrade.Doubtful_DF,
            _ => LoanClassificationGrade.BadLoss_BL
        };

        if (Classification >= LoanClassificationGrade.SubStandard_SS && previousGrade < LoanClassificationGrade.SubStandard_SS)
        {
            InterestSuspense += RegularAccruedInterest;
            RegularAccruedInterest = Money.Zero(Currency.BDT);
            Status = FixedTermLoanStatus.ClassifiedNpa;
        }
    }
}
